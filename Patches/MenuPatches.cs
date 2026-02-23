using HarmonyLib;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for GuiMenuMain - main menu
    /// </summary>
    [HarmonyPatch(typeof(GuiMenuMain))]
    public static class GuiMenuMainPatches
    {
        /// <summary>
        /// Main menu shown - announcement removed to avoid spam
        /// Menu items will be announced via button navigation
        /// </summary>
        [HarmonyPatch("OnShow")]
        [HarmonyPostfix]
        public static void OnShow_Postfix()
        {
            // Removed announcement - buttons announce themselves when navigated
        }
    }

    /// <summary>
    /// Patches for GuiMenu - in-game pause menu
    /// </summary>
    [HarmonyPatch(typeof(GuiMenu))]
    public static class GuiMenuPatches
    {
        /// <summary>
        /// Announce pause menu when shown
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

                manager.Speak("Game Menu. Use arrow keys to navigate, Enter to select.", true);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiMenu.OnShow patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for GuiAccessibility - accessibility settings menu
    /// </summary>
    [HarmonyPatch(typeof(GuiAccessibility))]
    public static class GuiAccessibilityPatches
    {
        /// <summary>
        /// Announce accessibility menu when shown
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

                manager.Speak("Accessibility Settings. Use arrow keys to navigate settings.", true);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiAccessibility.OnShow patch error: {ex.Message}");
            }
        }

        // Note: Setting change announcements commented out - QuestScript.Settings API not available
        // The settings menu will still be announced when shown, individual setting changes won't announce values
        // Players can use screen readers to read the current values on screen
    }

    /// <summary>
    /// Patches for GuiPrompt - confirmation dialogs and hints system
    /// </summary>
    [HarmonyPatch(typeof(GuiPrompt))]
    public static class GuiPromptPatches
    {
        /// <summary>
        /// Patch Show method to announce hints and prompts with actual text
        /// </summary>
        [HarmonyPatch("Show", new System.Type[] { typeof(string), typeof(string), typeof(System.Action) })]
        [HarmonyPrefix]
        public static void Show_Prefix(string text, string buttonOk)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Clean the text by removing color tags
                string cleanedText = System.Text.RegularExpressions.Regex.Replace(text, @"<color[^>]*>|</color>", "");
                
                // Remove extra line breaks and normalize whitespace
                cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, @"\n+", ". ");
                cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, @"\s+", " ");
                cleanedText = cleanedText.Trim();

                // Check if this is a hint (contains "What next?" or starts with typical hint text)
                bool isHint = cleanedText.Contains("What next?") || 
                              cleanedText.Contains("we encourage you to explore") ||
                              cleanedText.Contains("press[X]when you need");

                if (isHint)
                {
                    // Announce as a hint
                    MelonLoader.MelonLogger.Msg($"[HINT] {cleanedText}");
                    manager.Speak($"Hint: {cleanedText}", true);
                }
                else
                {
                    // Regular prompt - just announce the question
                    // Buttons will be announced by ButtonPatches when navigating
                    MelonLoader.MelonLogger.Msg($"[PROMPT] {cleanedText}");
                    manager.Speak(cleanedText, true);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiPrompt.Show patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Patch Show with two buttons (Ok/Cancel) - announce question only
        /// </summary>
        [HarmonyPatch("Show", new System.Type[] { typeof(string), typeof(string), typeof(string), typeof(System.Action), typeof(System.Action) })]
        [HarmonyPrefix]
        public static void Show_TwoButtons_Prefix(string text, string buttonOk, string buttonCancel)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Clean the text by removing color tags
                string cleanedText = System.Text.RegularExpressions.Regex.Replace(text, @"<color[^>]*>|</color>", "");
                
                // Remove extra line breaks and normalize whitespace
                cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, @"\n+", ". ");
                cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, @"\s+", " ");
                cleanedText = cleanedText.Trim();

                // Announce just the question - choices will be announced when navigating
                MelonLoader.MelonLogger.Msg($"[PROMPT] {cleanedText}");
                manager.Speak($"{cleanedText}", true);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiPrompt.Show (2 buttons) patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Patch ShowWithBody for prompts that have body text (hints with longer descriptions)
        /// </summary>
        [HarmonyPatch("ShowWithBody", new System.Type[] { typeof(string), typeof(string), typeof(string), typeof(System.Action) })]
        [HarmonyPrefix]
        public static void ShowWithBody_Prefix(string text, string bodyText, string buttonOk)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Combine text and bodyText
                string fullText = text;
                if (!string.IsNullOrEmpty(bodyText))
                {
                    fullText += ". " + bodyText;
                }

                // Clean the text by removing color tags
                string cleanedText = System.Text.RegularExpressions.Regex.Replace(fullText, @"<color[^>]*>|</color>", "");
                
                // Remove extra line breaks and normalize whitespace
                cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, @"\n+", ". ");
                cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, @"\s+", " ");
                cleanedText = cleanedText.Trim();

                // Check if this is a hint
                bool isHint = cleanedText.Contains("What next?") || 
                              cleanedText.Contains("we encourage you to explore") ||
                              cleanedText.Contains("press[X]when you need");

                if (isHint)
                {
                    MelonLoader.MelonLogger.Msg($"[HINT] {cleanedText}");
                    manager.Speak($"Hint: {cleanedText}", true);
                }
                else
                {
                    MelonLoader.MelonLogger.Msg($"[PROMPT] {cleanedText}");
                    manager.Speak(cleanedText, true);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiPrompt.ShowWithBody patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Patch ShowWithBody with two buttons (Ok/Cancel) - announce question + body only
        /// </summary>
        [HarmonyPatch("ShowWithBody", new System.Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(System.Action), typeof(System.Action) })]
        [HarmonyPrefix]
        public static void ShowWithBody_TwoButtons_Prefix(string text, string bodyText, string buttonOk, string buttonCancel)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Combine text and bodyText
                string fullText = text;
                if (!string.IsNullOrEmpty(bodyText))
                {
                    fullText += ". " + bodyText;
                }

                // Clean the text by removing color tags
                string cleanedText = System.Text.RegularExpressions.Regex.Replace(fullText, @"<color[^>]*>|</color>", "");
                
                // Remove extra line breaks and normalize whitespace
                cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, @"\n+", ". ");
                cleanedText = System.Text.RegularExpressions.Regex.Replace(cleanedText, @"\s+", " ");
                cleanedText = cleanedText.Trim();

                // Announce just the question - choices will be announced when navigating
                MelonLoader.MelonLogger.Msg($"[PROMPT] {cleanedText}");
                manager.Speak(cleanedText, true);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiPrompt.ShowWithBody (2 buttons) patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for GuiOptions - game options menu
    /// </summary>
    [HarmonyPatch(typeof(GuiOptions))]
    public static class GuiOptionsPatches
    {
        /// <summary>
        /// Options menu shown - announcement removed to avoid spam
        /// Options will be announced via UI navigation
        /// </summary>
        [HarmonyPatch("OnShow")]
        [HarmonyPostfix]
        public static void OnShow_Postfix()
        {
            // Removed announcement - UI elements announce themselves when navigated
        }
    }

    /// <summary>
    /// Patches for GuiSave - save/load game menu
    /// </summary>
    [HarmonyPatch(typeof(GuiSave))]
    public static class GuiSavePatches
    {
        /// <summary>
        /// Announce save menu when shown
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

                manager.Speak("Save and Load Menu. Use arrow keys to navigate save slots.", true);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiSave.OnShow patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for GuiChapterEnd - chapter end/transition screen.
    /// Chapter title announcements are handled by ChapterTitlePatches (Prop.FadeBG hook)
    /// which fires exactly when the title card fades onto screen at chapter START.
    /// Nothing needs to be announced here on the chapter-end/continue screen.
    /// </summary>
    [HarmonyPatch(typeof(GuiChapterEnd))]
    public static class GuiChapterEndPatches
    {
        // Intentionally empty - see ChapterTitlePatches.cs
    }}