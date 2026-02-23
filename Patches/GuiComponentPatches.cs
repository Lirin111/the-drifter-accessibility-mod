using HarmonyLib;
using PowerTools.QuestGui;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;
using UnityEngine;
using System;
using System.Linq;
using System.Reflection;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for Button GUI component
    /// The Button class uses a custom focus system with SetState method
    /// </summary>
    [HarmonyPatch(typeof(Button))]
    public static class ButtonPatches
    {
        private static Button _lastHoveredButton = null;
        private static string _lastHoveredButtonText = null;
        private static float _lastButtonAnnouncementTime = 0f;
        private static Type _eStateType;
        private static object _hoverStateValue;
        private static object _clickStateValue;
        private const float BUTTON_ANNOUNCEMENT_COOLDOWN = 0.5f; // 500ms cooldown

        static ButtonPatches()
        {
            try
            {
                // Get the private eState enum type using reflection
                _eStateType = typeof(Button).GetNestedType("eState", BindingFlags.NonPublic);

                if (_eStateType != null)
                {
                    _hoverStateValue = Enum.Parse(_eStateType, "Hover");
                    _clickStateValue = Enum.Parse(_eStateType, "Click");
                    MelonLoader.MelonLogger.Msg("[Accessibility] Successfully initialized ButtonPatches with eState enum");
                }
                else
                {
                    MelonLoader.MelonLogger.Error("[Accessibility] Could not find eState enum in Button class");
                }
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] ButtonPatches static constructor error: {ex.Message}");
            }
        }

        /// <summary>
        /// Patch the SetState method to detect when buttons enter Hover or Click state
        /// This is called whenever the button changes state (Default -> Hover -> Click -> Default)
        /// </summary>
        [HarmonyPatch("SetState", MethodType.Normal)]
        [HarmonyPrefix]
        public static void SetState_Prefix(Button __instance, object newState)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Check if entering Hover state
                if (newState != null && _hoverStateValue != null && newState.Equals(_hoverStateValue))
                {
                    string buttonText = __instance.Text;

                    // Map buttons are image-only – Text is empty, but Description is set from the prop
                    if (string.IsNullOrEmpty(buttonText))
                        buttonText = SystemText.Localize(__instance.Description);

                    string buttonName = __instance.gameObject.name;
                    float currentTime = UnityEngine.Time.time;

                    // Filter out non-announcement buttons (short names, internal names, or specific problematic names)
                    // Skip buttons with very short names or incomplete text (likely still initializing)
                    if (string.IsNullOrEmpty(buttonText) || buttonText.Length < 4)
                    {
                        MelonLoader.MelonLogger.Msg($"[Accessibility] Button hover FILTERED (short/incomplete text): '{buttonText}' ({buttonName})");
                        return;
                    }

                    // Filter specific problematic button text patterns that indicate incomplete initialization
                    string buttonTextLower = buttonText.ToLower();
                    string buttonNameLower = buttonName.ToLower();
                    
                    // Block incomplete/malformed text (missing characters, fragments)
                    // Also block buttons that are part of hidden/system UI
                    if (buttonTextLower.Length < 4 || // Too short = incomplete
                        buttonTextLower.EndsWith("c") && buttonTextLower.Length < 8 || // Fragments ending in 'c' like "creditc"
                        buttonTextLower == "languages" && !buttonText.Contains(":") || // "languages" without colon = not fully formatted
                        buttonNameLower.Contains("invisible") ||
                        buttonNameLower.Contains("hidden") || 
                        buttonTextLower.Contains("[debug]") ||
                        buttonText.Any(c => c < 32 && c != ' ')) // Control characters = malformed
                    {
                        MelonLoader.MelonLogger.Msg($"[Accessibility] Button hover FILTERED (malformed/system): '{buttonText}' ({buttonName})");
                        return;
                    }

                    // Check if this is the same button text as last time
                    bool sameButton = (buttonText == _lastHoveredButtonText);
                    bool cooldownExpired = (currentTime - _lastButtonAnnouncementTime) >= BUTTON_ANNOUNCEMENT_COOLDOWN;

                    // Only announce if it's a different button OR enough time has passed
                    if (!sameButton || cooldownExpired)
                    {
                        _lastHoveredButton = __instance;
                        _lastHoveredButtonText = buttonText;
                        _lastButtonAnnouncementTime = currentTime;

                        bool isClickable = __instance.Clickable;

                        if (!string.IsNullOrEmpty(buttonText))
                        {
                            MelonLoader.MelonLogger.Msg($"[Accessibility] Button hover: {buttonText}");
                            manager.AnnounceButton(buttonText, isClickable);
                        }
                    }
                    else
                    {
                        // Same button within cooldown - ignore
                        MelonLoader.MelonLogger.Msg($"[Accessibility] Button hover IGNORED (cooldown): {buttonText}");
                    }
                }
                // Reset when leaving hover state (going back to Default)
                else if (_lastHoveredButton == __instance)
                {
                    _lastHoveredButton = null;
                    // Don't clear _lastHoveredButtonText - keep it for cooldown check
                }
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] SetState patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for Label GUI component
    /// </summary>
    [HarmonyPatch(typeof(Label))]
    public static class LabelPatches
    {
        /// <summary>
        /// Announce label text when it changes (for important updates)
        /// </summary>
        [HarmonyPatch(nameof(Label.Text), MethodType.Setter)]
        [HarmonyPostfix]
        public static void TextSetter_Postfix(Label __instance, string value)
        {
            try
            {
                if (string.IsNullOrEmpty(value))
                    return;

                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Filter out credits/loading screen text (contains common credit keywords)
                string valueLower = value.ToLower();
                if (valueLower.Contains("powerhoof") || 
                    valueLower.Contains("adventure jam") ||
                    valueLower.Contains("bluecup") ||
                    valueLower.Contains("tortoisesvn") ||
                    valueLower.Contains("kdenlive") ||
                    valueLower.Contains("chris jones") ||
                    valueLower.Contains("officetools") ||
                    valueLower.Contains("tom dom") ||
                    valueLower.Contains("version") && valueLower.Contains("build") ||
                    value.Length > 200)  // Very long text is likely credits
                {
                    MelonLoader.MelonLogger.Msg($"[LABEL] FILTERED credits/system text: '{value.Substring(0, System.Math.Min(50, value.Length))}'");
                    return;
                }

                // Check label name for dialog-related keywords
                var labelNameLower = __instance.gameObject.name.ToLower();

                // Filter out percentage labels (from sliders)
                if (valueLower.Contains("%") || valueLower.Contains("percent"))
                {
                    MelonLoader.MelonLogger.Msg($"[LABEL] IGNORED percentage label (slider value): '{labelNameLower}'");
                    return;
                }

                // Dialog labels are handled by DialogPatches, ignore them here
                bool isDialog = labelNameLower.Contains("dialog") ||
                               labelNameLower.Contains("speech") ||
                               labelNameLower.Contains("say") ||
                               labelNameLower.Contains("subtitle");

                if (isDialog)
                {
                    MelonLoader.MelonLogger.Msg($"[LABEL] IGNORED dialog label (handled by DialogPatches): '{labelNameLower}'");
                    return;
                }

                // Important notifications only
                bool isImportant = labelNameLower.Contains("title") ||
                                  labelNameLower.Contains("notification") ||
                                  labelNameLower.Contains("status") ||
                                  labelNameLower.Contains("message") ||
                                  labelNameLower.Contains("warning") ||
                                  labelNameLower.Contains("error");

                if (isImportant)
                {
                    MelonLoader.MelonLogger.Msg($"[LABEL] Announcing important label: '{labelNameLower}'");
                    manager.Speak(value, false);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Label.Text setter patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for Slider GUI component
    /// </summary>
    [HarmonyPatch(typeof(Slider))]
    public static class SliderPatches
    {
        private static Slider _lastFocusedSlider = null;
        private static string _lastAnnouncedText = "";
        private static float _lastSliderAnnouncementTime = 0f;
        private const float SLIDER_ANNOUNCEMENT_COOLDOWN = 0.15f; // 150ms between announcements

        /// <summary>
        /// Announce slider text when focused (uses slider's display text)
        /// </summary>
        [HarmonyPatch("SetState")]
        [HarmonyPrefix]
        public static void SetState_Prefix(Slider __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Check if slider is becoming focused
                if (__instance.Focused && _lastFocusedSlider != __instance)
                {
                    _lastFocusedSlider = __instance;
                    
                    // Use the slider's Text property which has the properly formatted value
                    string sliderText = __instance.Text;
                    if (string.IsNullOrEmpty(sliderText))
                    {
                        // Fallback to percentage if no text is set
                        string sliderName = __instance.gameObject.name.Replace("Slider", "").Replace("slider", "").Trim();
                        int percentage = Mathf.RoundToInt(__instance.Ratio * 100);
                        sliderText = $"{sliderName}: {percentage} percent";
                    }

                    _lastAnnouncedText = sliderText;
                    manager.Speak(sliderText, true);
                    MelonLoader.MelonLogger.Msg($"[SLIDER] Focused: {sliderText}");
                    _lastSliderAnnouncementTime = Time.unscaledTime;
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Slider.SetState patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce slider text when value changes (extracts just the value part)
        /// </summary>
        [HarmonyPatch(nameof(Slider.Text), MethodType.Setter)]
        [HarmonyPostfix]
        public static void TextSetter_Postfix(Slider __instance, string value)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Only announce if this is the focused slider
                if (!__instance.Focused || __instance != _lastFocusedSlider)
                    return;

                // Only announce if text actually changed
                if (value == _lastAnnouncedText)
                    return;

                // Rate limit announcements to prevent spam
                float currentTime = Time.unscaledTime;
                if (currentTime - _lastSliderAnnouncementTime < SLIDER_ANNOUNCEMENT_COOLDOWN)
                    return;

                _lastAnnouncedText = value;
                _lastSliderAnnouncementTime = currentTime;

                // Extract just the value part after the colon
                string announcement = value;
                if (value.Contains(":"))
                {
                    announcement = value.Substring(value.IndexOf(':') + 1).Trim();
                }

                manager.Speak(announcement, true);
                MelonLoader.MelonLogger.Msg($"[SLIDER] Value changed: {announcement}");
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Slider.Text setter patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for TextField GUI component
    /// </summary>
    [HarmonyPatch(typeof(TextField))]
    public static class TextFieldPatches
    {
        /// <summary>
        /// Announce text field focus
        /// </summary>
        [HarmonyPatch("OnFocus")]
        [HarmonyPostfix]
        public static void OnFocus_Postfix(TextField __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                string fieldName = __instance.gameObject.name;
                string currentText = __instance.Text;

                if (string.IsNullOrEmpty(currentText))
                {
                    manager.Speak($"{fieldName}, text field, empty", true);
                }
                else
                {
                    manager.Speak($"{fieldName}, text field, {currentText}", true);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] TextField.OnFocus patch error: {ex.Message}");
            }
        }
    }
}
