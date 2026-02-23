using HarmonyLib;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;
using TheDrifterAccessibility.ScreenReader;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for GuiMap – the fast-travel map screen.
    /// The map has image-only buttons whose Text is empty but Description is
    /// populated from the corresponding Prop (see GuiMap.SetupButton).
    /// ButtonPatches handles per-button hover announcements via the Description
    /// fallback; this patch fires after OnShow and overwrites with a combined
    /// "Travel map: [location]" announcement so the player gets context + location.
    /// </summary>
    [HarmonyPatch(typeof(GuiMap), "OnShow")]
    public static class MapPatches
    {
        // Known map button names in GuiMap
        private static readonly string[] ButtonNames =
            { "Sister", "Newspaper", "Dr", "Car", "Bridge", "Cemetery" };

        [HarmonyPostfix]
        public static void OnShow_Postfix(GuiMap __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Find which button NavigateToControl just focused
                string focusedDesc = null;
                foreach (string name in ButtonNames)
                {
                    try
                    {
                        var btn = __instance.Button(name);
                        if (btn != null && btn.Focused && btn.Visible)
                        {
                            string desc = btn.Description;
                            if (!string.IsNullOrEmpty(desc))
                                focusedDesc = SystemText.Localize(desc);
                            break;
                        }
                    }
                    catch { }
                }

                string announcement = string.IsNullOrEmpty(focusedDesc)
                    ? "Travel map. Use D-pad to choose a location."
                    : $"Travel map. {focusedDesc}";

                MelonLoader.MelonLogger.Msg($"[MAP] Opened – announcing: \"{announcement}\"");

                // Cancel the earlier per-button announcement (from ButtonPatches) and
                // speak the combined context + location in one call.
                NVDAWrapper.SpeakWithInterrupt(announcement);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[MAP] OnShow patch error: {ex.Message}");
            }
        }
    }
}
