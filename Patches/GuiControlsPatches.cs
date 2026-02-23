using HarmonyLib;
using TheDrifterAccessibility.Core;
using PowerTools.Quest;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for GuiControls - the controls/help screen
    /// </summary>
    [HarmonyPatch(typeof(GuiControls))]
    public static class GuiControlsPatches
    {
        /// <summary>
        /// Announce controller scheme when controls menu is shown
        /// </summary>
        [HarmonyPatch("OnShow")]
        [HarmonyPostfix]
        public static void OnShow_Postfix()
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Build comprehensive controller scheme announcement
                string controlsText = GetControlsText();
                
                // Announce with interruption to immediately provide the information
                manager.Speak(controlsText, true);
                
                MelonLoader.MelonLogger.Msg($"[CONTROLS] Announced controls menu");
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiControls.OnShow patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Get full controller scheme text
        /// </summary>
        private static string GetControlsText()
        {
            // Default to controller scheme (most common for accessibility)
            bool isController = true;

            if (isController)
            {
                return "Controls Menu. Controller scheme: " +
                       "Left stick to move character. " +
                       "Right stick to look around and highlight interactive objects. " +
                       "A button or right trigger to interact with highlighted objects and advance dialogue. " +
                       "Left trigger to open inventory wheel. " +
                       "Left bumper or right bumper to cycle through inventory items. " +
                       "B button to unequip current item. " +
                       "Y button to craft or combine items. " +
                       "X button to show hint for current situation. " +
                       "Start button to open game menu. " +
                       "Back button to show this controls screen. " +
                       "Press B or back button to close this menu.";
            }
            else
            {
                return "Controls Menu. Keyboard and mouse controls: " +
                       "Arrow keys or WASD to move character. " +
                       "Mouse to look around and highlight interactive objects. " +
                       "Left click to interact with highlighted objects. " +
                       "Right click to use equipped item on object. " +
                       "I key or mouse wheel to open inventory. " +
                       "Tab to cycle inventory items. " +
                       "Space to show hint. " +
                       "Escape to open game menu. " +
                       "F1 to show this controls screen. " +
                       "Press Escape to close this menu.";
            }
        }
    }
}
