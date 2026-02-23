using HarmonyLib;
using TheDrifterAccessibility.Core;
using PowerTools.Quest;
using UnityEngine;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for GuiControllerTute - tutorial system with controller button hints
    /// </summary>
    [HarmonyPatch(typeof(GuiControllerTute))]
    public static class GuiControllerTutePatches
    {
        private static GuiControllerTute.ePopup _lastAnnouncedPopup = GuiControllerTute.ePopup.None;

        /// <summary>
        /// Announce tutorial popups with controller button information
        /// </summary>
        [HarmonyPatch("ShowPopup")]
        [HarmonyPostfix]
        public static void ShowPopup_Postfix(GuiControllerTute.ePopup popup)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Don't re-announce the same popup
                if (popup == _lastAnnouncedPopup)
                    return;

                _lastAnnouncedPopup = popup;

                // Announce tutorial based on popup type
                string tutorialText = GetTutorialText(popup);
                if (!string.IsNullOrEmpty(tutorialText))
                {
                    manager.Speak(tutorialText, true);
                    MelonLoader.MelonLogger.Msg($"[TUTORIAL] {tutorialText}");
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiControllerTute.ShowPopup patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get tutorial text for specific popup
        /// </summary>
        private static string GetTutorialText(GuiControllerTute.ePopup popup)
        {
            switch (popup)
            {
                case GuiControllerTute.ePopup.Icons:
                    return "Tutorial: Use right stick to look around and identify interactive objects. Press A button or right trigger to interact with highlighted objects.";
                case GuiControllerTute.ePopup.Inventory:
                    return "Tutorial: Press left trigger to open inventory wheel. Press left bumper or right bumper to cycle through items. Press A to use equipped item. Press B to unequip.";
                case GuiControllerTute.ePopup.None:
                    return null;
                default:
                    return $"Tutorial: {popup}";
            }
        }

        /// <summary>
        /// Announce active button hints (DISABLED - too spammy)
        /// </summary>
        [HarmonyPatch("SetActiveButtons", typeof(int))]
        [HarmonyPostfix]
        public static void SetActiveButtons_Postfix(int buttonsMask)
        {
            // DISABLED: Announcing available actions during gameplay is too spammy
            // Tutorial announcements are only done via ShowPopup when tutorials first appear
        }
    }
}
