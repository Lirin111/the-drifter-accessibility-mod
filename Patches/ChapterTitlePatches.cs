using HarmonyLib;
using PowerTools;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;
using TheDrifterAccessibility.ScreenReader;
// NOTE: Tolk is intentionally NOT used here.
// Tolk_DetectScreenReader() hangs the Unity process on this game (documented in AccessibilityManager).
// NVDA is called directly instead.

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches Prop.FadeBG to detect when a chapter title card fades onto screen.
    /// Prop script names TxtChapter, TxtChapter1, TxtChapter2, TxtChapter3 are the
    /// in-game chapter title graphics.  When one fades IN (start=0, end=1) we
    /// immediately speak "Chapter N: Title" via Tolk (with NVDA fallback).
    /// This is intentionally independent of AccessibilityManager so it is never
    /// filtered, de-duplicated or blocked by hotspot/dialog suppression logic.
    /// </summary>
    [HarmonyPatch(typeof(Prop), "FadeBG")]
    public static class ChapterTitlePatches
    {
        // No Tolk fields – Tolk crashes this game (see AccessibilityManager comment)

        /// <param name="__instance">The Prop being faded</param>
        /// <param name="start">Alpha at start of fade (0 = invisible)</param>
        /// <param name="end">Alpha at end   of fade (1 = fully visible)</param>
        [HarmonyPrefix]
        public static void FadeBG_Prefix(Prop __instance, float start, float end)
        {
            try
            {
                // Only care about fade-IN (invisible → visible)
                if (start != 0f || end <= 0f)
                    return;

                string propName = __instance.ScriptName;

                // Only the TxtChapter* props are chapter title cards
                if (propName == null || !propName.StartsWith("TxtChapter"))
                    return;

                // Determine chapter number from prop name suffix or live game state
                int chapterNumber = ResolveChapterNumber(propName);
                if (chapterNumber <= 0)
                    return;

                // Read the selected game language so the announcement matches
                // what's on screen.  NOTE: this call is safe (no Tolk) – the crash
                // that triggered the EN-only workaround was caused by Tolk, not this.
                string language = "EN";
                try { language = PowerQuest.Get.Settings.Language ?? "EN"; } catch { }

                string announcement = ChapterInfo.FormatAnnouncement(chapterNumber, language);

                MelonLoader.MelonLogger.Msg($"[CHAPTER-TITLE] Announcing: \"{announcement}\" (prop: {propName}, lang: {language})");

                SpeakViaScreenReader(announcement);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[CHAPTER-TITLE] FadeBG patch error: {ex.Message}");
            }
        }

        // ---------------------------------------------------------------
        // Helpers
        // ---------------------------------------------------------------

        /// <summary>
        /// Map prop name → chapter number.
        /// Named props: TxtChapter1 → 1, TxtChapter2 → 2, TxtChapter3 → 3.
        /// Generic "TxtChapter" uses QuestScript.E.Chapter (chapters 4-10).
        /// </summary>
        private static int ResolveChapterNumber(string propName)
        {
            // Named props with a numeric suffix
            if (propName.Length > "TxtChapter".Length)
            {
                string suffix = propName.Substring("TxtChapter".Length);
                if (int.TryParse(suffix, out int n))
                    return n;
            }

            // Generic TxtChapter – read live from game state
            try
            {
                var globals = GlobalScriptBase<GlobalScript>.Script;
                if (globals != null)
                    return globals.Chapter;
            }
            catch { }
            return 0;
        }

        /// <summary>
        /// Speak through NVDA directly.
        /// Tolk is intentionally skipped – Tolk_DetectScreenReader() hangs this game.
        /// We call with interrupt=true so the announcement fires immediately.
        /// </summary>
        private static void SpeakViaScreenReader(string text)
        {
            try
            {
                NVDAWrapper.SpeakWithInterrupt(text);
                MelonLoader.MelonLogger.Msg($"[CHAPTER-TITLE] NVDA spoke: \"{text}\"");
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[CHAPTER-TITLE] NVDA speak failed: {ex.Message}");
            }
        }
    }
}
