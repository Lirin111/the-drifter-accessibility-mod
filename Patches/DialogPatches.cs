using HarmonyLib;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;
using System;
using System.Reflection;
using System.Collections.Generic;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// DISABLED: GuiSpeechBoxComponent patch to prevent duplicate announcements
    /// Character.StartSay already handles all dialogue announcements
    /// Keeping this code for reference but NOT patching it
    /// </summary>
    // [HarmonyPatch]  <-- DISABLED
    public static class GuiSpeechBoxComponentPatches
    {
        /// <summary>
        /// DISABLED to prevent duplicates - Character.StartSay handles all announcements
        /// </summary>
        // [HarmonyPatch(typeof(GuiSpeechBoxComponent), "StartSay")]  <-- DISABLED
        // [HarmonyPostfix]  <-- DISABLED
        public static void StartSay_Postfix(GuiSpeechBoxComponent __instance, Character character, string text, int currLineId, bool background)
        {
            // This patch is DISABLED - not being called
            // All dialogue announcements happen in Character.StartSay patch instead
        }
    }

    /// <summary>
    /// PRIMARY patch on Character.StartSay to announce character dialogue
    /// Uses SystemText.GetDisplayText to properly localize text to match game language
    /// IMPORTANT: This is the ONLY patch that announces - GuiSpeechBoxComponent is DISABLED to prevent duplicates
    /// </summary>
    [HarmonyPatch(typeof(Character), "StartSay", new System.Type[] { typeof(string), typeof(int), typeof(bool) })]
    public static class CharacterStartSayPatches
    {
        private static string _lastDialogueText = null;
        private static float _lastDialogueTime = 0f;
        private const float DUPLICATE_PREVENTION_WINDOW = 0.5f; // Prevent same dialogue within 500ms

        [HarmonyPostfix]
        public static void StartSay_Postfix(Character __instance, string line, int id, bool background)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive() || !manager.AnnounceDialogs)
                    return;

                // Respect game's subtitle setting - don't announce if subtitles are disabled
                var powerQuest = PowerQuest.Get;
                if (powerQuest != null && powerQuest.Settings != null)
                {
                    // SpeechOnly means subtitles are OFF - don't announce text that's not visible
                    if (powerQuest.Settings.DialogDisplay == QuestSettings.eDialogDisplay.SpeechOnly)
                    {
                        return;
                    }
                }

                // Get character name - use ScriptName only
                // Do NOT use Description - it contains hotspot descriptions, not character names!
                string characterName = __instance?.ScriptName ?? "Unknown";

                // CRITICAL: Manually localize the text using SystemText.GetDisplayText
                // The 'line' parameter is the ORIGINAL English, we must localize it ourselves
                string localizedLine = SystemText.GetDisplayText(line, id, __instance?.ScriptName, __instance?.IsPlayer ?? false);

                if (string.IsNullOrEmpty(localizedLine))
                    return;

                // ROBUST duplicate prevention with time window
                float currentTime = UnityEngine.Time.time;
                float timeSinceLastDialogue = currentTime - _lastDialogueTime;
                
                if (localizedLine == _lastDialogueText && timeSinceLastDialogue < DUPLICATE_PREVENTION_WINDOW)
                {
                    // Same dialogue within prevention window - skip it
                    MelonLoader.MelonLogger.Msg($"[DIALOG] BLOCKED duplicate: '{localizedLine}' (within {timeSinceLastDialogue:F3}s)");
                    return;
                }

                // Update tracking before announcing
                _lastDialogueText = localizedLine;
                _lastDialogueTime = currentTime;

                MelonLoader.MelonLogger.Msg($"[DIALOG] Character: {characterName} | Localized: '{localizedLine}' | ID: {id}");
                
                // Announce with localized text - use interrupt=false to avoid cutting off previous speech
                manager.AnnounceDialog(characterName, localizedLine);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[DIALOG] Character.StartSay patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patch GuiImageDialog to announce conversation options when navigating with controller
    /// This is the main dialog GUI that displays conversation topics/choices
    /// </summary>
    [HarmonyPatch(typeof(PowerTools.Quest.GuiImageDialog))]
    public static class GuiImageDialogPatches
    {
        private static DialogOption _lastAnnouncedOption = null;

        /// <summary>
        /// Announce when conversation menu opens
        /// </summary>
        [HarmonyPatch("OnEnable")]
        [HarmonyPostfix]
        public static void OnEnable_Postfix()
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                var currentDialog = PowerQuest.Get?.GetCurrentDialog();
                if (currentDialog != null)
                {
                    int count = currentDialog.NumOptionsEnabled;
                    if (count > 0)
                    {
                        MelonLoader.MelonLogger.Msg($"[DIALOG] Conversation menu opened with {count} options");
                        manager.Speak($"Conversation menu. {count} choices. Use shoulder buttons to navigate.", true);
                    }
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[DIALOG] GuiImageDialog.OnEnable patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce when dialog option selection changes
        /// This is called when navigating with shoulder buttons (L/R) or mouse hover
        /// </summary>
        [HarmonyPatch("SelectOption")]
        [HarmonyPatch(new Type[] { typeof(DialogOption) })]
        [HarmonyPostfix]
        public static void SelectOption_Postfix(DialogOption option)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Skip if same option (prevents spam during mouse hover)
                if (option == _lastAnnouncedOption)
                    return;

                _lastAnnouncedOption = option;

                // Null check
                if (option == null)
                    return;

                // Get the option text using SystemText.Localize to match game language
                string optionText = SystemText.Localize(option.Text);

                if (string.IsNullOrEmpty(optionText))
                    return;

                // Clean up the text (remove number prefixes like "1. ")
                optionText = System.Text.RegularExpressions.Regex.Replace(optionText, @"^\d+\.\s*", "");

                // Determine if this is a new/used topic
                string status = option.Used ? "asked" : "new";

                MelonLoader.MelonLogger.Msg($"[DIALOG OPTION] Selected: '{optionText}' | Status: {status}");

                // IMPORTANT: Use interrupt=true so navigating quickly through options
                // cancels previous speech immediately (like hotspot scanning)
                manager.Speak($"{optionText}, {status}", true);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[DIALOG] GuiImageDialog.SelectOption patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patch GuiControllerTopics to announce conversation topics when navigating with controller
    /// This is the topics wheel/inventory used during conversations
    /// </summary>
    [HarmonyPatch(typeof(PowerTools.Quest.GuiControllerTopics))]
    public static class GuiControllerTopicsPatches
    {
        private static IInventory _lastAnnouncedTopic = null;

        /// <summary>
        /// Announce when topic selection changes
        /// This is called when navigating with shoulder buttons (L/R) in the topics menu
        /// </summary>
        [HarmonyPatch("SelectOption")]
        [HarmonyPatch(new Type[] { typeof(IInventory) })]
        [HarmonyPostfix]
        public static void SelectOption_Postfix(IInventory option)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Skip if same topic (prevents spam during mouse hover)
                if (option == _lastAnnouncedTopic)
                    return;

                _lastAnnouncedTopic = option;

                // Null check
                if (option == null)
                    return;

                // Get the topic description using SystemText.Localize to match game language
                string topicText = SystemText.Localize(option.Description);

                if (string.IsNullOrEmpty(topicText))
                    topicText = option.ScriptName; // Fallback to script name

                MelonLoader.MelonLogger.Msg($"[TOPIC] Selected: '{topicText}'");

                // IMPORTANT: Use interrupt=true so navigating quickly through topics
                // cancels previous speech immediately (like hotspot scanning)
                manager.Speak($"{topicText}, topic", true);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[TOPIC] GuiControllerTopics.SelectOption patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for DialogOption - individual conversation choices
    /// NOTE: Dialog options are announced via GuiImageDialog.SelectOption patch above
    /// DialogOption doesn't have methods we can easily patch, so we detect via SelectOption
    /// </summary>
    [HarmonyPatch(typeof(DialogOption))]
    public static class DialogOptionPatches
    {
        /// <summary>
        /// Announce when option visibility changes
        /// </summary>
        [HarmonyPatch(nameof(DialogOption.Show))]
        [HarmonyPostfix]
        public static void Show_Postfix(DialogOption __instance)
        {
            try
            {
                // Option is now visible - will be announced when text updates via TextMesh patch
                // The TextMesh patch detects dialog options by parent name and uses interrupt=true
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] DialogOption.Show patch error: {ex.Message}");
            }
        }
    }

}
