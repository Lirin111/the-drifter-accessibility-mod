using HarmonyLib;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for QuestText component - the core text rendering system
    /// This handles ALL displayed text in the game
    /// </summary>
    [HarmonyPatch(typeof(QuestText))]
    public static class QuestTextPatches
    {
        private static string _lastAnnouncedText = null;
        private static float _lastAnnouncementTime = 0f;
        private const float DUPLICATE_PREVENTION_WINDOW = 0.5f; // Prevent same text within 500ms
        private static bool _hasGameStarted = false; // Track if we're past initial loading

        /// <summary>
        /// Clear last announced text to allow re-announcement
        /// </summary>
        public static void ClearLastText()
        {
            _lastAnnouncedText = null;
        }
        
        /// <summary>
        /// Check if text should be blocked (loading screens, credits, etc.)
        /// </summary>
        private static bool ShouldBlockText(string text, UnityEngine.Transform transform)
        {
            // Get current scene name
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            
            // BLOCK: Loading screens and intro sequences
            if (sceneName.Contains("Loading") || sceneName.Contains("Intro") || sceneName.Contains("Splash"))
            {
                return true;
            }
            
            // BLOCK: Credits text (contains typical credit phrases)
            if (text.Contains("--") || // Credit section markers
                text.Contains("NOVAMORTIS") ||
                text.Contains("PRESS TO START") ||
                text.Contains("new game") && text.Contains("continue") ||
                text.Contains("Localization Lead") ||
                text.Contains("Writing, Design and Code") ||
                text.Contains("Art Direction") ||
                text.Contains("Voice Direction") ||
                text.Contains("Made With PowerQuest") ||
                text.Contains("Sound Design") ||
                text.Contains("Background Art") ||
                text.Contains("Testing") ||
                text.Contains("Casting Director") ||
                text.Contains("Special Thanks") ||
                text.Contains("Additional Assets") ||
                text.Contains("Voiceover Mastering") ||
                text.Contains("Strange Signals PR") ||
                text.Contains("Adventure Jam") ||
                text.Contains("Chris Jones and AGS") ||
                text.Contains("Headphones Recommended") ||
                text.Contains("Demo") && text.Contains("v1.") ||
                text.Contains("Main Menu") && text.Contains("Use arrow keys") ||
                text.Contains("The Drifter") && text.Contains("Use arrow keys") ||
                System.Text.RegularExpressions.Regex.IsMatch(text, @"^v\d+\.\d+"))
            {
                return true;
            }
            
            // BLOCK: Loading percentages
            if (text.Contains("%") && text.Length < 10)
            {
                return true;
            }
            
            // BLOCK: During initial load (before actual gameplay starts)
            // Allow text only after we've seen some actual game content
            if (!_hasGameStarted)
            {
                var powerQuest = PowerQuest.Get;
                if (powerQuest != null)
                {
                    // Game has started if we have a current room that's not the main menu
                    var currentRoom = powerQuest.GetCurrentRoom();
                    if (currentRoom != null && !currentRoom.ScriptName.Contains("Menu") && !currentRoom.ScriptName.Contains("Intro"))
                    {
                        _hasGameStarted = true;
                    }
                    else
                    {
                        // Still in menu/intro - block most text except essential UI
                        bool isEssentialUI = transform.name.Contains("Button") || 
                                           transform.name.Contains("Label") ||
                                           transform.parent?.name.Contains("Menu") == true;
                        
                        if (!isEssentialUI)
                        {
                            return true; // Block non-essential text during startup
                        }
                    }
                }
            }
            
            return false;
        }

        /// <summary>
        /// Patch SetText to announce all text that appears on screen
        /// </summary>
        [HarmonyPatch(nameof(QuestText.SetText))]
        [HarmonyPostfix]
        public static void SetText_Postfix(QuestText __instance, string text)
        {
            try
            {
                if (string.IsNullOrEmpty(text))
                    return;

                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Get transform early for multiple checks
                var transform = __instance.transform;
                
                // CRITICAL: Block loading screens, credits, and startup spam
                if (ShouldBlockText(text, transform))
                {
                    return;
                }

                // Check if this is dialog text or UI text based on context
                // Dialog text typically has a character associated with it
                var isDialog = transform.name.Contains("Dialog") ||
                              transform.name.Contains("Speech") ||
                              transform.parent?.name.Contains("Speech") == true;

                if (isDialog)
                {
                    // This is likely character dialog - will be handled by GuiSpeechBoxComponent patch
                    return;
                }

                // BLOCK: GuiPrompt text (handled by GuiPromptPatches explicitly)
                // This prevents announcing the question + all button text together
                bool isPromptText = transform.name.Contains("Prompt") ||
                                   transform.parent?.name.Contains("Prompt") == true ||
                                   transform.GetComponentInParent<GuiPrompt>() != null;
                
                if (isPromptText)
                {
                    MelonLoader.MelonLogger.Msg($"[QuestText] SKIPPING GuiPrompt text (handled by GuiPromptPatches): '{text}'");
                    return;
                }

                // Respect game's subtitle setting - don't announce narration if subtitles are disabled
                var powerQuest = PowerQuest.Get;
                if (powerQuest != null)
                {
                    // SpeechOnly means subtitles are OFF - don't announce text that's not visible
                    if (powerQuest.Settings != null && powerQuest.Settings.DialogDisplay == QuestSettings.eDialogDisplay.SpeechOnly)
                    {
                        return;
                    }

                    // Check game state
                    bool isDialogActive = powerQuest.GetCurrentDialog() != null;
                    bool isBlocked = powerQuest.GetBlocked();
                    bool isCharacterTalking = false;

                    try
                    {
                        var characters = powerQuest.GetCharacters_SaveFlagNotDirtied();
                        if (characters != null)
                        {
                            foreach (var character in characters)
                            {
                                if (character != null && character.Talking)
                                {
                                    isCharacterTalking = true;
                                    break;
                                }
                            }
                        }
                    }
                    catch { }

                    // ALWAYS check if this is ANY hotspot/character/prop description to avoid duplicates
                    // PowerQuestPatches handles ALL game object announcements
                    // Check if this text matches ANY visible hotspot, not just the mouse-over one
                    try
                    {
                        bool isGameObjectText = false;
                        string normalizedText = text.Trim().TrimEnd('.', '!', '?', ' ');
                        
                        // Get all hotspots in the current room
                        var currentRoom = powerQuest.GetCurrentRoom();
                        if (currentRoom != null)
                        {
                            var hotspots = currentRoom.GetHotspots_SaveFlagNotDirtied();
                            if (hotspots != null)
                            {
                                foreach (var hotspot in hotspots)
                                {
                                    if (hotspot != null && !string.IsNullOrEmpty(hotspot.Description))
                                    {
                                        string hotspotDesc = SystemText.Localize(hotspot.Description).Trim().TrimEnd('.', '!', '?', ' ');
                                        if (normalizedText == hotspotDesc)
                                        {
                                            isGameObjectText = true;
                                            MelonLoader.MelonLogger.Msg($"[QuestText] SKIPPING hotspot description: '{text}' (matches {hotspot.ScriptName})");
                                            break;
                                        }
                                    }
                                }
                            }
                            
                            // Also check props in the room
                            if (!isGameObjectText)
                            {
                                var props = currentRoom.GetProps_SaveFlagNotDirtied();
                                if (props != null)
                                {
                                    foreach (var prop in props)
                                    {
                                        if (prop != null && !string.IsNullOrEmpty(prop.Description))
                                        {
                                            string propDesc = SystemText.Localize(prop.Description).Trim().TrimEnd('.', '!', '?', ' ');
                                            if (normalizedText == propDesc)
                                            {
                                                isGameObjectText = true;
                                                MelonLoader.MelonLogger.Msg($"[QuestText] SKIPPING prop description: '{text}' (matches {prop.ScriptName})");
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        
                        // Also check characters (they're global, not room-specific)
                        if (!isGameObjectText)
                        {
                            var characters = powerQuest.GetCharacters_SaveFlagNotDirtied();
                            if (characters != null)
                            {
                                foreach (var character in characters)
                                {
                                    if (character != null && !string.IsNullOrEmpty(character.Description))
                                    {
                                        string charDesc = SystemText.Localize(character.Description).Trim().TrimEnd('.', '!', '?', ' ');
                                        if (normalizedText == charDesc)
                                        {
                                            isGameObjectText = true;
                                            MelonLoader.MelonLogger.Msg($"[QuestText] SKIPPING character description: '{text}' (matches {character.ScriptName})");
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        
                        if (isGameObjectText)
                            return;
                    }
                    catch (System.Exception ex)
                    {
                        MelonLoader.MelonLogger.Warning($"[QuestText] Hotspot check error: {ex.Message}");
                    }
                    
                    // During blocked states (dialogue/cutscene), ONLY announce actual narration
                    // Block everything else to prevent hotspot re-announcements
                    if (isDialogActive || isBlocked || isCharacterTalking)
                    {
                        // Only announce if this looks like narration (not hotspot text)
                        // Narration typically appears in the display box, not as hover text
                        // Reuse 'transform' variable already declared at the top
                        bool isDisplayBox = transform.name.Contains("Display") || 
                                          transform.parent?.name.Contains("Display") == true;
                        
                        if (!isDisplayBox)
                        {
                            // Not from display box during blocked state - skip it
                            return;
                        }
                    }
                }

                // ROBUST duplicate prevention with time window
                float currentTime = UnityEngine.Time.time;
                float timeSinceLastAnnouncement = currentTime - _lastAnnouncementTime;
                
                // Normalize text for comparison (trim trailing punctuation)
                string normalizedTextDupe = text.TrimEnd('.', '!', '?', ' ');
                string normalizedLastDupe = (_lastAnnouncedText ?? "").TrimEnd('.', '!', '?', ' ');
                
                if (normalizedTextDupe == normalizedLastDupe && !string.IsNullOrEmpty(normalizedLastDupe) && 
                    timeSinceLastAnnouncement < DUPLICATE_PREVENTION_WINDOW)
                {
                    // Same text within prevention window - skip it
                    return;
                }

                // Update tracking before announcing
                _lastAnnouncedText = text;
                _lastAnnouncementTime = currentTime;

                // Announce general text display (narration)
                manager.Speak(text, false);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] QuestText.SetText patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Patch the text property setter - DISABLED to prevent duplicates
        /// SetText already handles all announcements
        /// </summary>
        [HarmonyPatch(nameof(QuestText.text), MethodType.Setter)]
        [HarmonyPostfix]
        public static void TextSetter_Postfix(QuestText __instance, string value)
        {
            // DISABLED: Do nothing here to prevent duplicate announcements
            // SetText patch already handles everything
            return;
        }
    }
}
