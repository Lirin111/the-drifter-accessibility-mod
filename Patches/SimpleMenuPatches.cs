using HarmonyLib;
using PowerTools.QuestGui;
using TheDrifterAccessibility.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Simple patches that monitor UI focus and selections
    /// Uses Unity's event system to detect what's being interacted with
    /// </summary>
    public class SimpleMenuPatches
    {
        private static GameObject _lastSelectedObject = null;
        private static float _lastCheckTime = 0f;
        private static readonly float CHECK_INTERVAL = 0.1f; // Check 10 times per second

        /// <summary>
        /// This runs every frame to check what UI element is selected/focused
        /// </summary>
        [HarmonyPatch(typeof(UnityEngine.UI.Selectable), nameof(UnityEngine.UI.Selectable.OnSelect))]
        [HarmonyPostfix]
        public static void OnSelectUI_Postfix(UnityEngine.UI.Selectable __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Get the selected GameObject
                GameObject selected = __instance.gameObject;

                // Only announce if it's a new selection
                if (selected == _lastSelectedObject)
                    return;

                _lastSelectedObject = selected;

                // Try to get text from various UI components
                string text = GetTextFromGameObject(selected);

                if (!string.IsNullOrEmpty(text))
                {
                    manager.Speak($"{text}, button", false);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] OnSelectUI patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Monitor what the EventSystem thinks is selected
        /// </summary>
        public static void CheckCurrentSelection()
        {
            try
            {
                // Throttle checks
                if (Time.time - _lastCheckTime < CHECK_INTERVAL)
                    return;

                _lastCheckTime = Time.time;

                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Get Unity's EventSystem
                var eventSystem = EventSystem.current;
                if (eventSystem == null)
                    return;

                // Get currently selected GameObject
                GameObject selected = eventSystem.currentSelectedGameObject;
                if (selected == null)
                    return;

                // Only announce if it's a new selection
                if (selected == _lastSelectedObject)
                    return;

                _lastSelectedObject = selected;

                // Get text from the GameObject
                string text = GetTextFromGameObject(selected);

                if (!string.IsNullOrEmpty(text))
                {
                    MelonLoader.MelonLogger.Msg($"[Accessibility] Selected: {text}");
                    manager.Speak(text, false);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] CheckCurrentSelection error: {ex.Message}");
            }
        }

        /// <summary>
        /// Extract text from various UI component types
        /// </summary>
        private static string GetTextFromGameObject(GameObject obj)
        {
            if (obj == null)
                return null;

            // Try Unity UI Text
            var uiText = obj.GetComponent<UnityEngine.UI.Text>();
            if (uiText != null && !string.IsNullOrEmpty(uiText.text))
                return uiText.text;

            // Try TextMesh
            var textMesh = obj.GetComponent<TextMesh>();
            if (textMesh != null && !string.IsNullOrEmpty(textMesh.text))
                return textMesh.text;

            // Try PowerTools Button
            var button = obj.GetComponent<Button>();
            if (button != null && !string.IsNullOrEmpty(button.Text))
                return button.Text;

            // Try PowerTools Label
            var label = obj.GetComponent<Label>();
            if (label != null && !string.IsNullOrEmpty(label.Text))
                return label.Text;

            // Try getting from children
            uiText = obj.GetComponentInChildren<UnityEngine.UI.Text>();
            if (uiText != null && !string.IsNullOrEmpty(uiText.text))
                return uiText.text;

            textMesh = obj.GetComponentInChildren<TextMesh>();
            if (textMesh != null && !string.IsNullOrEmpty(textMesh.text))
                return textMesh.text;

            // Fallback to GameObject name
            return obj.name;
        }
    }

    /// <summary>
    /// Patch PowerTools Button class to announce on pointer enter
    /// </summary>
    [HarmonyPatch(typeof(Button))]
    public static class ButtonPointerPatches
    {
        private static Button _lastHoveredButton = null;

        /// <summary>
        /// Patch OnPointerEnter instead of OnMouseEnter
        /// </summary>
        [HarmonyPatch("OnPointerEnter")]
        [HarmonyPostfix]
        public static void OnPointerEnter_Postfix(Button __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Avoid repeating
                if (_lastHoveredButton == __instance)
                    return;

                _lastHoveredButton = __instance;

                string buttonText = __instance.Text;
                if (!string.IsNullOrEmpty(buttonText))
                {
                    MelonLoader.MelonLogger.Msg($"[Accessibility] Button hover: {buttonText}");
                    manager.AnnounceButton(buttonText, __instance.Clickable);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] OnPointerEnter patch error: {ex.Message}");
            }
        }
    }
}
