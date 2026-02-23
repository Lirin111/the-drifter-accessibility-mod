using System;
using System.Collections.Generic;
using System.Text;
using TheDrifterAccessibility.ScreenReader;
using UnityEngine;

namespace TheDrifterAccessibility.Core
{
    /// <summary>
    /// Central manager for all accessibility features
    /// Handles TTS output, focus tracking, and audio cues
    /// </summary>
    public class AccessibilityManager
    {
        private static AccessibilityManager _instance;
        public static AccessibilityManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new AccessibilityManager();
                return _instance;
            }
        }

        // Settings
        public bool Enabled { get; set; } = true;
        public bool AnnounceFocus { get; set; } = true;
        public bool AnnounceMenus { get; set; } = true;
        public bool AnnounceDialogs { get; set; } = true;
        public bool AnnounceHotspots { get; set; } = true;
        public bool AnnounceInventory { get; set; } = true;
        public bool PlayAudioCues { get; set; } = true;
        public float SpeechRate { get; set; } = 1.0f;
        public bool InterruptOnNewText { get; set; } = true;

        // State tracking
        private string _lastSpokenText = "";
        private float _lastSpeechTime = 0f;
        private string _currentFocusedElement = "";
        private readonly Queue<string> _speechQueue = new Queue<string>();
        private bool _isSpeaking = false;

        // Track last announced game object separately (to prevent re-announcing during dialog)
        private string _lastAnnouncedObjectCore = "";
        private float _lastObjectAnnouncementTime = 0f;
        private const float OBJECT_REANNOUNCE_COOLDOWN = 5.0f; // Don't re-announce same object for 5 seconds
        private const float MIN_HOTSPOT_ANNOUNCEMENT_INTERVAL = 0.05f; // Minimum 50ms between hotspot changes
        
        // Track last announced hotspot/character specifically to prevent re-announcement after interaction
        private string _lastAnnouncedHotspot = "";
        private float _lastHotspotAnnouncementTime = 0f;
        private const float HOTSPOT_REANNOUNCE_COOLDOWN = 8.0f; // Longer cooldown for hotspots after interaction

        // Track dialogue/narration sequences to block hotspot announcements during speech
        private float _lastDialogueTime = 0f;
        private const float DIALOGUE_SEQUENCE_TIMEOUT = 3.0f; // Consider dialogue "active" for 3s after last line
        private bool _blockHotspots = false; // Direct flag to block hotspot announcements
        private float _blockHotspotsUntilTime = 0f; // Timestamp when to stop blocking

        // Screen reader detection
        public enum ScreenReaderType
        {
            None,
            Tolk,
            NVDA,
            SAPI
        }

        public ScreenReaderType ActiveScreenReader { get; private set; } = ScreenReaderType.None;

        private AccessibilityManager() { }

        /// <summary>
        /// Initialize the accessibility system
        /// </summary>
        public void Initialize()
        {
            MelonLoader.MelonLogger.Msg("[Accessibility] Initializing Accessibility Manager...");

            try
            {
                // TOLK is causing the game to hang, trying NVDA directly only
                MelonLoader.MelonLogger.Msg("[Accessibility] TOLK disabled due to hanging issue. Trying NVDA directly...");

                if (NVDAWrapper.IsRunning)
                {
                    ActiveScreenReader = ScreenReaderType.NVDA;
                    MelonLoader.MelonLogger.Msg("[Accessibility] Using NVDA directly");
                }
                else
                {
                    MelonLoader.MelonLogger.Warning("[Accessibility] NVDA not detected. Make sure NVDA is running before starting the game.");
                    ActiveScreenReader = ScreenReaderType.None;
                }

                // Announce startup
                if (IsScreenReaderActive())
                {
                    MelonLoader.MelonLogger.Msg("[Accessibility] Screen reader active, announcing startup...");
                    Speak("The Drifter Accessibility Mod Loaded. Controller-based audio game for blind players.", true);
                    MelonLoader.MelonLogger.Msg("[Accessibility] Startup announcement sent.");
                }
                else
                {
                    MelonLoader.MelonLogger.Warning("[Accessibility] No screen reader active. Mod will log text to MelonLoader console instead.");
                    MelonLoader.MelonLogger.Msg("[TTS] The Drifter Accessibility Mod Loaded. Controller-based audio game for blind players.");
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Initialization failed: {ex.Message}");
                MelonLoader.MelonLogger.Error($"[Accessibility] Stack trace: {ex.StackTrace}");
                ActiveScreenReader = ScreenReaderType.None;
            }

            MelonLoader.MelonLogger.Msg("[Accessibility] Initialization complete.");
        }

        /// <summary>
        /// Shutdown the accessibility system
        /// </summary>
        public void Shutdown()
        {
            MelonLoader.MelonLogger.Msg("[Accessibility] Shutting down Accessibility Manager...");

            if (ActiveScreenReader == ScreenReaderType.Tolk)
            {
                TolkWrapper.Shutdown();
            }

            ActiveScreenReader = ScreenReaderType.None;
        }

        /// <summary>
        /// Check if a screen reader is active
        /// </summary>
        public bool IsScreenReaderActive()
        {
            return ActiveScreenReader != ScreenReaderType.None && Enabled;
        }

        /// <summary>
        /// Speak text using the active screen reader
        /// </summary>
        /// <param name="text">Text to speak</param>
        /// <param name="interrupt">Whether to interrupt current speech</param>
        public void Speak(string text, bool interrupt = false)
        {
            if (!Enabled || string.IsNullOrWhiteSpace(text))
                return;

            // Clean up text
            text = CleanText(text);

            // Get current time
            float currentTime = UnityEngine.Time.time;

            // CRITICAL: Block hotspot/game object announcements during active dialogue sequences
            bool isGameObject = text.Contains(", hotspot") || text.Contains(", character") ||
                               text.Contains(", prop") || text.Contains(", scenery");
            
            if (isGameObject)
            {
                // Check if blocking flag is active
                if (_blockHotspots && currentTime < _blockHotspotsUntilTime)
                {
                    float timeRemaining = _blockHotspotsUntilTime - currentTime;
                    MelonLoader.MelonLogger.Msg($"[SPEAK] *** BLOCKED hotspot (flag active, {timeRemaining:F1}s remaining): '{text}' ***");
                    return;
                }
                
                // Also check timing-based block
                if (IsDialogueSequenceActive())
                {
                    float timeSinceDialogue = currentTime - _lastDialogueTime;
                    MelonLoader.MelonLogger.Msg($"[SPEAK] *** BLOCKED hotspot (dialogue active {timeSinceDialogue:F1}s ago): '{text}' ***");
                    return;
                }
            }

            // DIAGNOSTIC: Log EVERY speak attempt
            float timeSinceLastSpeak = currentTime - _lastSpeechTime;
            MelonLoader.MelonLogger.Msg($"[SPEAK] Text: '{text}' | Interrupt: {interrupt} | LastText: '{_lastSpokenText}' | TimeSince: {timeSinceLastSpeak:F3}s");

            // NEVER repeat the same text, regardless of time
            // Only announce when the text actually CHANGES
            // Normalize by trimming and removing trailing punctuation for comparison
            string normalizedText = text.TrimEnd('.', '!', '?', ' ');
            string normalizedLast = (_lastSpokenText ?? "").TrimEnd('.', '!', '?', ' ');
            
            if (normalizedText == normalizedLast && !string.IsNullOrEmpty(normalizedLast))
            {
                MelonLoader.MelonLogger.Msg($"[SPEAK] BLOCKED - Duplicate (normalized: '{normalizedText}' vs '{normalizedLast}')");
                return;
            }

            // Extract core text for comparison (text before comma)
            string currentCore = text.Contains(",") ? text.Substring(0, text.IndexOf(',')).Trim() : text;
            string lastCore = !string.IsNullOrEmpty(_lastSpokenText) && _lastSpokenText.Contains(",") 
                ? _lastSpokenText.Substring(0, _lastSpokenText.IndexOf(',')).Trim() 
                : (_lastSpokenText ?? "");

            // For game objects with interrupt=true (rapid scanning), ALWAYS allow different objects through
            // This enables quick hotspot scanning with immediate feedback
            if (isGameObject && interrupt)
            {
                // Only block if it's EXACTLY the same object, otherwise let it through
                if (currentCore == lastCore && !string.IsNullOrEmpty(lastCore))
                {
                    MelonLoader.MelonLogger.Msg($"[SPEAK] BLOCKED - Same object with interrupt ('{currentCore}')");
                    return;
                }
                
                // Different object detected - interrupt flag will cause SpeakWithInterrupt to be used
                // which atomically cancels then speaks to prevent queuing
                MelonLoader.MelonLogger.Msg($"[SPEAK] INTERRUPT - New object: '{currentCore}' (was: '{lastCore}')");
            }
            else
            {
                // Non-interrupt or non-game-object: apply normal duplicate prevention
                // Block if the text is very similar (same core text, different suffix)
                if (currentCore == lastCore && !string.IsNullOrEmpty(lastCore))
                {
                    MelonLoader.MelonLogger.Msg($"[SPEAK] BLOCKED - Same core text ('{currentCore}' vs '{lastCore}')");
                    return;
                }

                // Special cooldown for game objects (without interrupt)
                if (isGameObject)
                {
                    float timeSinceLastObject = currentTime - _lastObjectAnnouncementTime;

                    if (currentCore == _lastAnnouncedObjectCore && timeSinceLastObject < OBJECT_REANNOUNCE_COOLDOWN)
                    {
                        MelonLoader.MelonLogger.Msg($"[SPEAK] BLOCKED - Same game object '{currentCore}' within {OBJECT_REANNOUNCE_COOLDOWN}s (elapsed: {timeSinceLastObject:F3}s)");
                        return;
                    }
                }
            }

            // Update object tracking for game objects
            if (isGameObject)
            {
                _lastAnnouncedObjectCore = currentCore;
                _lastObjectAnnouncementTime = currentTime;
                MelonLoader.MelonLogger.Msg($"[SPEAK] Game object tracked: '{currentCore}'");
            }

            // Text is different - announce it and update tracking
            _lastSpokenText = text;
            _lastSpeechTime = currentTime;

            try
            {
                MelonLoader.MelonLogger.Msg($"[SPEAK] SENDING TO NVDA: '{text}'");

                switch (ActiveScreenReader)
                {
                    case ScreenReaderType.NVDA:
                        // Use atomic cancel+speak for interrupt to prevent queuing
                        if (interrupt)
                        {
                            MelonLoader.MelonLogger.Msg($"[SPEAK] Using SpeakWithInterrupt for immediate cancel+speak");
                            NVDAWrapper.SpeakWithInterrupt(text);
                        }
                        else
                            NVDAWrapper.Speak(text);
                        break;

                    case ScreenReaderType.Tolk:
                    case ScreenReaderType.None:
                    default:
                        // Log for debugging when no screen reader
                        MelonLoader.MelonLogger.Msg($"[TTS] {text}");
                        break;
                }
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Speak failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce UI element with context
        /// </summary>
        /// <param name="elementType">Type of element (button, label, etc.) - NOT USED per user request</param>
        /// <param name="text">Element text</param>
        /// <param name="additionalInfo">Additional context</param>
        public void AnnounceElement(string elementType, string text, string additionalInfo = null)
        {
            if (!Enabled)
                return;

            // User requested no prefixes/suffixes like "button", "slider", "menu item"
            // Just announce the clean text with additional info if available
            StringBuilder sb = new StringBuilder();
            sb.Append(text);

            if (!string.IsNullOrEmpty(additionalInfo))
            {
                sb.Append(", ");
                sb.Append(additionalInfo);
            }

            // Do NOT append elementType - user wants clean text only
            // sb.Append(", ");
            // sb.Append(elementType);

            Speak(sb.ToString(), InterruptOnNewText);
        }

        /// <summary>
        /// Announce button
        /// </summary>
        public void AnnounceButton(string text, bool enabled = true)
        {
            if (!AnnounceMenus)
                return;

            // Just announce the text, no "button" suffix
            // User requested clean text only, no prefixes/suffixes
            Speak(text, true);
        }

        /// <summary>
        /// Announce menu item
        /// </summary>
        public void AnnounceMenuItem(string text, int index = -1, int total = -1)
        {
            if (!AnnounceMenus)
                return;

            string position = (index >= 0 && total > 0)
                ? $"{index + 1} of {total}"
                : null;
            AnnounceElement("menu item", text, position);
        }

        /// <summary>
        /// Announce dialog text (character speech)
        /// </summary>
        public void AnnounceDialog(string characterName, string dialogText)
        {
            if (!AnnounceDialogs)
                return;

            // Block hotspots during dialogue to prevent interruption
            BlockHotspots(5.0f);

            // Clear hover state when dialogue starts to prevent re-announcement
            try
            {
                var patchType = System.Type.GetType("TheDrifterAccessibility.Patches.PowerQuestPatches, TheDrifterAccessibility");
                if (patchType != null)
                {
                    var clearMethod = patchType.GetMethod("ClearHoverState", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                    if (clearMethod != null)
                    {
                        clearMethod.Invoke(null, null);
                    }
                }
            }
            catch { }

            string fullText = string.IsNullOrEmpty(characterName)
                ? dialogText
                : $"{characterName}: {dialogText}";

            Speak(fullText, false);
        }

        /// <summary>
        /// Check if hotspots should be blocked right now
        /// </summary>
        public bool ShouldBlockHotspots()
        {
            if (_blockHotspots && UnityEngine.Time.time < _blockHotspotsUntilTime)
            {
                return true;
            }
            
            // Timeout expired - clear flag
            if (_blockHotspots && UnityEngine.Time.time >= _blockHotspotsUntilTime)
            {
                _blockHotspots = false;
                MelonLoader.MelonLogger.Msg("[Accessibility] Hotspot blocking expired - hotspots can be announced again");
            }
            
            return false;
        }

        /// <summary>
        /// Block hotspot announcements for a specified duration
        /// </summary>
        public void BlockHotspots(float durationSeconds)
        {
            _blockHotspots = true;
            _blockHotspotsUntilTime = UnityEngine.Time.time + durationSeconds;
            MelonLoader.MelonLogger.Msg($"[Accessibility] *** BLOCKING HOTSPOTS for {durationSeconds}s ***");
        }

        /// <summary>
        /// Check if we're currently in an active dialogue/narration sequence
        /// Returns true if dialogue happened recently (within DIALOGUE_SEQUENCE_TIMEOUT)
        /// </summary>
        public bool IsDialogueSequenceActive()
        {
            float timeSinceLastDialogue = UnityEngine.Time.time - _lastDialogueTime;
            bool isActive = timeSinceLastDialogue < DIALOGUE_SEQUENCE_TIMEOUT;
            
            if (timeSinceLastDialogue < 10.0f) // Only log if recent
            {
                MelonLoader.MelonLogger.Msg($"[DIALOGUE-CHECK] IsActive: {isActive} | Time since last: {timeSinceLastDialogue:F1}s | Threshold: {DIALOGUE_SEQUENCE_TIMEOUT}s");
            }
            
            return isActive;
        }

        /// <summary>
        /// Announce hotspot/interactive object
        /// </summary>
        public void AnnounceHotspot(string description, string objectType = "hotspot")
        {
            if (!AnnounceHotspots)
                return;

            // Check if we recently announced this same hotspot
            float currentTime = UnityEngine.Time.time;
            float timeSinceLastHotspot = currentTime - _lastHotspotAnnouncementTime;
            
            if (description == _lastAnnouncedHotspot && timeSinceLastHotspot < HOTSPOT_REANNOUNCE_COOLDOWN)
            {
                MelonLoader.MelonLogger.Msg($"[HOTSPOT] Blocked re-announcement of '{description}' (elapsed: {timeSinceLastHotspot:F1}s)");
                return;
            }
            
            // Update tracking
            _lastAnnouncedHotspot = description;
            _lastHotspotAnnouncementTime = currentTime;

            AnnounceElement(objectType, description);
        }

        /// <summary>
        /// Announce inventory item
        /// </summary>
        public void AnnounceInventoryItem(string itemName, string description = null, int index = -1, int total = -1)
        {
            if (!AnnounceInventory)
                return;

            StringBuilder sb = new StringBuilder();
            sb.Append(itemName);

            if (!string.IsNullOrEmpty(description))
            {
                sb.Append(". ");
                sb.Append(description);
            }

            if (index >= 0 && total > 0)
            {
                sb.Append($". Item {index + 1} of {total}");
            }

            Speak(sb.ToString(), InterruptOnNewText);
        }

        /// <summary>
        /// Announce focus change
        /// </summary>
        public void AnnounceFocusChange(string elementName, string elementType)
        {
            if (!AnnounceFocus)
                return;

            string focusText = $"Focused on {elementName}, {elementType}";

            if (focusText != _currentFocusedElement)
            {
                _currentFocusedElement = focusText;
                Speak(focusText, true);
            }
        }

        /// <summary>
        /// Stop current speech
        /// </summary>
        public void StopSpeech()
        {
            switch (ActiveScreenReader)
            {
                case ScreenReaderType.NVDA:
                    NVDAWrapper.CancelSpeech();
                    break;

                case ScreenReaderType.Tolk:
                case ScreenReaderType.None:
                default:
                    // Nothing to stop
                    break;
            }

            _isSpeaking = false;
        }

        /// <summary>
        /// Clean and normalize text for speech
        /// </summary>
        private string CleanText(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Remove rich text tags (Unity/HTML)
            text = System.Text.RegularExpressions.Regex.Replace(text, @"<[^>]+>", "");

            // Remove color codes and formatting (common patterns: &h123, &#123, &x123)
            text = System.Text.RegularExpressions.Regex.Replace(text, @"&[hx#]\w+", "");

            // Remove HTML entities (&#123; or &nbsp;)
            text = System.Text.RegularExpressions.Regex.Replace(text, @"&#?\w+;", "");

            // Remove shortcut key indicators (&F in &File becomes File)
            text = System.Text.RegularExpressions.Regex.Replace(text, @"&([A-Za-z])", "$1");

            // Remove any remaining standalone & followed by numbers
            text = System.Text.RegularExpressions.Regex.Replace(text, @"&\d+", "");

            // Replace common symbols (only if they appear as standalone or with spaces)
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s&\s", " and ");
            text = text.Replace(" @ ", " at ");
            text = text.Replace(" # ", " number ");
            text = text.Replace(" $ ", " dollar ");
            text = text.Replace(" % ", " percent ");

            // Normalize whitespace
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ");
            text = text.Trim();

            return text;
        }

        /// <summary>
        /// Repeat last spoken text
        /// </summary>
        public void RepeatLastText()
        {
            if (!string.IsNullOrEmpty(_lastSpokenText))
            {
                Speak(_lastSpokenText, true);
            }
        }
    }
}
