using HarmonyLib;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for Hotspot - interactive world objects
    /// NOTE: Hotspot hover detection has been moved to PowerQuestPatches.cs Update method
    /// to centralize hotspot announcements and prevent double announcements.
    /// This file only contains OnInteraction patch to manage interaction tracking.
    /// </summary>
    [HarmonyPatch(typeof(Hotspot))]
    public static class HotspotPatches
    {
        private static Hotspot _lastHoveredHotspot = null;

        /// <summary>
        /// Track interaction to prevent re-announcement after dialogue
        /// </summary>
        [HarmonyPatch("OnInteraction")]
        [HarmonyPrefix]
        public static void OnInteraction_Prefix(Hotspot __instance, eQuestVerb verb)
        {
            try
            {
                // When user interacts with hotspot, clear it from hover tracking
                // This prevents re-announcement after the interaction dialogue finishes
                if (_lastHoveredHotspot == __instance)
                {
                    _lastHoveredHotspot = null;
                }
                
                // Don't announce the interaction itself - let the dialogue/narration play
                // The hotspot was already announced on hover
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Hotspot.OnInteraction patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for Character - NPCs and interactive characters
    /// NOTE: Character hover detection has been moved to PowerQuestPatches.cs Update method.
    /// This file is kept for potential future character-specific patches.
    /// </summary>
    [HarmonyPatch(typeof(Character))]
    public static class CharacterPatches
    {
        // Character hover announcements handled by PowerQuestPatches.Update
    }

    /// <summary>
    /// Patches for Prop - non-interactive decorative objects
    /// NOTE: Prop hover detection has been moved to PowerQuestPatches.cs Update method.
    /// This file is kept for potential future prop-specific patches.
    /// </summary>
    [HarmonyPatch(typeof(Prop))]
    public static class PropPatches
    {
        // Prop hover announcements handled by PowerQuestPatches.Update
    }
}
