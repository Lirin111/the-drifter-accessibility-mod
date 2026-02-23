using System.Collections.Generic;

namespace TheDrifterAccessibility.Core
{
    /// <summary>
    /// Chapter title data and localised announcement builder.
    /// English subtitles are sourced from the actual in-game title-card sprites.
    /// Polish subtitles are provided for the game's custom language slot ("Custom").
    /// For all other language codes only the word "Chapter" / "Prologue" is translated;
    /// the subtitle stays in English (as confirmed from the game assets).
    /// </summary>
    public static class ChapterInfo
    {
        // ── English subtitles ── confirmed from in-game title-card sprites ──────
        private static readonly Dictionary<int, string> TitlesEN = new Dictionary<int, string>
        {
            {  1, "Welcoming Party"     },
            {  2, "Deceased Estate"     },
            {  3, "From Out The Grave"  },
            {  4, "The Hunter Hunted"   },
            {  5, "Chains That Bind"    },
            {  6, "Best Laid Plans"     },
            {  7, "Rogue Hypothesis"    },
            {  8, "A Lesson in History" },
            {  9, "Ascent into Madness" },
            { 10, "Epilogue"            },
        };

        // ── Polish subtitles ── used when Settings.Language == "Custom" ─────────
        private static readonly Dictionary<int, string> TitlesPL = new Dictionary<int, string>
        {
            {  1, "Przyjęcie Powitalne"      },
            {  2, "Odziedziczona Posiadłość" },
            {  3, "Z Głębin Grobu"           },
            {  4, "Łowca Schwytany"          },
            {  5, "Pęta Które Wiążą"         },
            {  6, "Najlepsze Plany"          },
            {  7, "Fałszywa Hipoteza"        },
            {  8, "Lekcja Historii"          },
            {  9, "Wstąpienie w Obłęd"       },
            { 10, "Epilog"                   },
        };

        // ── Localised word for "Chapter" ─────────────────────────────────────────
        // The game's built-in language codes follow the PowerQuest convention (2-letter
        // uppercase, e.g. "EN", "FR").  The custom/community translation slot is always
        // called "Custom" regardless of the actual language loaded via translation.csv.
        private static readonly Dictionary<string, string> ChapterPrefix =
            new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "EN",     "Chapter"  },
            { "FR",     "Chapitre" },
            { "DE",     "Kapitel"  },
            { "ES",     "Capítulo" },
            { "IT",     "Capitolo" },
            { "PT",     "Capítulo" },
            { "RU",     "Глава"    },
            { "Custom", "Rozdział" },   // Polish via translation.csv
        };

        // ── Localised word for "Prologue" (chapter 0 / pre-chapter 1) ────────────
        private static readonly Dictionary<string, string> ProloguePrefix =
            new Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            { "EN",     "Prologue" },
            { "FR",     "Prologue" },
            { "DE",     "Prolog"   },
            { "ES",     "Prólogo"  },
            { "IT",     "Prologo"  },
            { "PT",     "Prólogo"  },
            { "RU",     "Пролог"   },
            { "Custom", "Prolog"   },   // Polish
        };

        // ── Public API ──────────────────────────────────────────────────────────

        /// <summary>
        /// Build the announcement string spoken when a chapter title card fades in.
        ///
        /// Examples:
        ///   FormatAnnouncement(1, "EN")     → "Chapter 1: Welcoming Party"
        ///   FormatAnnouncement(1, "Custom") → "Rozdział 1: Przyjęcie Powitalne"
        ///   FormatAnnouncement(1, "FR")     → "Chapitre 1: Welcoming Party"
        ///   FormatAnnouncement(0, "EN")     → "Prologue: Train"
        ///   FormatAnnouncement(0, "Custom") → "Prolog: Pociąg"
        /// </summary>
        public static string FormatAnnouncement(int chapterNumber, string languageCode)
        {
            if (string.IsNullOrEmpty(languageCode))
                languageCode = "EN";

            // Polish is loaded via the game's custom translation slot
            bool isPolish = string.Equals(languageCode, "Custom",
                                          System.StringComparison.OrdinalIgnoreCase);

            // ── Prologue (chapter 0 has no number on screen) ──
            if (chapterNumber == 0)
            {
                if (!ProloguePrefix.TryGetValue(languageCode, out string pword))
                    pword = ProloguePrefix["EN"];
                string pSub = isPolish ? "Pociąg" : "Train";
                return $"{pword}: {pSub}";
            }

            // ── Numbered chapter ──
            Dictionary<int, string> titles = isPolish ? TitlesPL : TitlesEN;
            if (!titles.TryGetValue(chapterNumber, out string subtitle))
                TitlesEN.TryGetValue(chapterNumber, out subtitle);

            if (!ChapterPrefix.TryGetValue(languageCode, out string prefix))
                prefix = ChapterPrefix["EN"];

            return string.IsNullOrEmpty(subtitle)
                ? $"{prefix} {chapterNumber}"
                : $"{prefix} {chapterNumber}: {subtitle}";
        }

        /// <summary>Legacy helper – English only.</summary>
        public static string FormatChapterAnnouncement(int chapterNumber)
            => FormatAnnouncement(chapterNumber, "EN");

        /// <summary>Legacy helper – English subtitle only.</summary>
        public static string GetChapterTitle(int chapterNumber)
        {
            TitlesEN.TryGetValue(chapterNumber, out string t);
            return t ?? string.Empty;
        }
    }
}
