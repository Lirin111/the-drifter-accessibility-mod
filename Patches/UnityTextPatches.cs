using HarmonyLib;
using TheDrifterAccessibility.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for Unity's native text components
    /// Since PowerTools Label.Text is never called, try Unity's Text component
    /// </summary>
    [HarmonyPatch(typeof(UnityEngine.UI.Text))]
    public static class UnityTextPatches
    {
        private static string _lastUnityTextValue = "";
        private static float _lastUnityTextTime = 0f;
        private const float UNITY_TEXT_COOLDOWN = 0.5f;

        /// <summary>
        /// Patch Unity Text.text property setter
        /// </summary>
        [HarmonyPatch(nameof(UnityEngine.UI.Text.text), MethodType.Setter)]
        [HarmonyPostfix]
        public static void TextSetter_Postfix(UnityEngine.UI.Text __instance, string value)
        {
            try
            {
                // DIAGNOSTIC: Log ALL Unity Text updates with text longer than 10 characters
                if (!string.IsNullOrEmpty(value) && value.Length > 10)
                {
                    var textName = __instance.gameObject.name;
                    var parentName = __instance.transform.parent?.gameObject.name ?? "NO_PARENT";
                    MelonLoader.MelonLogger.Msg($"[UNITY_TEXT] Text '{textName}' (parent: '{parentName}') set to: '{value.Substring(0, System.Math.Min(80, value.Length))}'");
                }

                if (string.IsNullOrEmpty(value))
                    return;

                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Avoid duplicate announcements of the same text
                float currentTime = UnityEngine.Time.time;
                if (value == _lastUnityTextValue && (currentTime - _lastUnityTextTime) < UNITY_TEXT_COOLDOWN)
                {
                    return;
                }

                // Check text component name for dialog-related keywords
                var textNameLower = __instance.gameObject.name.ToLower();
                var parentNameLower = __instance.transform.parent?.gameObject.name.ToLower() ?? "";

                // Dialog-related names
                bool isDialog = textNameLower.Contains("dialog") ||
                               textNameLower.Contains("speech") ||
                               textNameLower.Contains("say") ||
                               textNameLower.Contains("subtitle") ||
                               textNameLower.Contains("conversation") ||
                               parentNameLower.Contains("dialog") ||
                               parentNameLower.Contains("speech") ||
                               parentNameLower.Contains("say");

                if (isDialog && value.Length > 5)
                {
                    MelonLoader.MelonLogger.Msg($"[UNITY_TEXT] Announcing dialog: '{textNameLower}' / parent: '{parentNameLower}'");
                    _lastUnityTextValue = value;
                    _lastUnityTextTime = currentTime;
                    manager.Speak(value, false);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Unity Text.text setter patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for TextMesh component (legacy 3D text)
    /// Uses debouncing to handle typewriter text animation
    /// </summary>
    [HarmonyPatch(typeof(UnityEngine.TextMesh))]
    public static class TextMeshPatches
    {
        // Track text updates per TextMesh instance
        private static System.Collections.Generic.Dictionary<UnityEngine.TextMesh, TextUpdateTracker> _trackers =
            new System.Collections.Generic.Dictionary<UnityEngine.TextMesh, TextUpdateTracker>();

        private class TextUpdateTracker
        {
            public string CurrentText = "";
            public float LastUpdateTime = 0f;
            public bool HasBeenAnnounced = false;
        }

        private const float DEBOUNCE_DELAY = 0.15f; // Wait 150ms after text stops changing

        /// <summary>
        /// Patch TextMesh.text property setter
        /// </summary>
        [HarmonyPatch(nameof(UnityEngine.TextMesh.text), MethodType.Setter)]
        [HarmonyPostfix]
        public static void TextSetter_Postfix(UnityEngine.TextMesh __instance, string value)
        {
            try
            {
                if (string.IsNullOrEmpty(value) || value.Length < 5)
                    return;

                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Get or create tracker for this TextMesh
                if (!_trackers.ContainsKey(__instance))
                {
                    _trackers[__instance] = new TextUpdateTracker();
                }

                var tracker = _trackers[__instance];
                float currentTime = UnityEngine.Time.time;

                // Check if text changed
                if (value != tracker.CurrentText)
                {
                    // Text is changing - update tracker and reset announcement flag
                    tracker.CurrentText = value;
                    tracker.LastUpdateTime = currentTime;
                    tracker.HasBeenAnnounced = false;
                }
                else
                {
                    // Text hasn't changed - check if we should announce it
                    float timeSinceLastUpdate = currentTime - tracker.LastUpdateTime;

                    if (!tracker.HasBeenAnnounced && timeSinceLastUpdate >= DEBOUNCE_DELAY)
                    {
                        // Text has been stable for DEBOUNCE_DELAY - announce it!
                        var textName = __instance.gameObject.name;
                        var parentName = __instance.transform.parent?.gameObject.name.ToLower() ?? "";

                        // Check if this is a dialog option (part of dialog tree)
                        bool isDialogOption = parentName.Contains("option") ||
                                             parentName.Contains("choice") ||
                                             parentName.Contains("dialog");

                        // Only announce if this is the main 'Text' component (not shadow/outline copies)
                        if (textName == "Text")
                        {
                            MelonLoader.MelonLogger.Msg($"[TEXTMESH] Announcing stable text (interrupt={isDialogOption}): '{value.Substring(0, System.Math.Min(80, value.Length))}'");

                            tracker.HasBeenAnnounced = true;

                            // Dialog options should INTERRUPT, regular dialog should NOT
                            manager.Speak(value, isDialogOption);
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] TextMesh.text setter patch error: {ex.Message}");
            }
        }
    }
}
