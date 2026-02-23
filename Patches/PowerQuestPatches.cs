using HarmonyLib;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;
using System.Reflection;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for PowerQuest main class to detect hover changes on world objects
    /// PowerQuest manages all hotspot/character/prop hover detection centrally
    /// </summary>
    [HarmonyPatch(typeof(PowerQuest))]
    public static class PowerQuestPatches
    {
        private static IQuestClickable _lastHoveredClickable = null;
        private static string _lastHoveredObjectName = null;
        private static FieldInfo _mouseOverClickableField;
        private static FieldInfo _displayActiveField;

        /// <summary>
        /// Public method to clear hover state when dialogue/narration starts
        /// Called from AccessibilityManager when dialogue is announced
        /// </summary>
        public static void ClearHoverState()
        {
            _lastHoveredObjectName = null;
            _lastHoveredClickable = null;
        }

        static PowerQuestPatches()
        {
            try
            {
                // Get the private m_mouseOverClickable field using reflection
                _mouseOverClickableField = typeof(PowerQuest).GetField("m_mouseOverClickable", BindingFlags.NonPublic | BindingFlags.Instance);

                if (_mouseOverClickableField != null)
                {
                    MelonLoader.MelonLogger.Msg("[Accessibility] Successfully found m_mouseOverClickable field");
                }
                else
                {
                    MelonLoader.MelonLogger.Error("[Accessibility] Could not find m_mouseOverClickable field");
                }

                // Get the private m_displayActive field to detect narration
                _displayActiveField = typeof(PowerQuest).GetField("m_displayActive", BindingFlags.NonPublic | BindingFlags.Instance);

                if (_displayActiveField != null)
                {
                    MelonLoader.MelonLogger.Msg("[Accessibility] Successfully found m_displayActive field");
                }
                else
                {
                    MelonLoader.MelonLogger.Error("[Accessibility] Could not find m_displayActive field");
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] PowerQuestPatches static constructor error: {ex.Message}");
            }
        }

        /// <summary>
        /// Patch the Update method to detect hover changes
        /// This runs every frame and checks if the hovered object changed
        /// </summary>
        [HarmonyPatch("Update")]
        [HarmonyPostfix]
        public static void Update_Postfix(PowerQuest __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // COMPREHENSIVE BLOCKING CHECK - Block hotspots during:
                // 1. Dialogue trees (conversation choices)
                bool isDialogActive = __instance.GetCurrentDialog() != null;
                
                // 2. Cutscenes/Interactions (game blocking state)
                bool isBlocked = __instance.GetBlocked();
                
                // 3. Narration being displayed
                bool isDisplayActive = false;
                if (_displayActiveField != null)
                {
                    isDisplayActive = (bool)_displayActiveField.GetValue(__instance);
                }
                
                // 4. Any character is talking (dialogue speech)
                bool isCharacterTalking = false;
                try
                {
                    var characters = __instance.GetCharacters_SaveFlagNotDirtied();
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

                // If ANY of these conditions are true, block hotspot announcements
                bool shouldBlockHotspots = isDialogActive || isBlocked || isDisplayActive || isCharacterTalking;

                if (shouldBlockHotspots)
                {
                    // DON'T clear tracking - just skip announcements
                    // Keeping tracking prevents re-announcement when blocking ends if mouse hasn't moved
                    // This fixes "hotspot, dialogue, hotspot, dialogue" pattern
                    return;
                }

                // Get current hovered object using reflection
                if (_mouseOverClickableField == null)
                    return;

                IQuestClickable currentHovered = _mouseOverClickableField.GetValue(__instance) as IQuestClickable;

                // Only log on actual changes, not every frame

                // Get the unique identifier for the current object
                string currentObjectName = null;
                if (currentHovered != null)
                {
                    currentObjectName = currentHovered.ScriptName;
                }

                // If no object is currently hovered, clear clickable but KEEP the last name
                // This prevents re-announcing if hovering over the same object again shortly after
                if (currentHovered == null)
                {
                    _lastHoveredClickable = null;
                    // Don't clear _lastHoveredObjectName to prevent re-announcement on hover flicker
                    return;
                }

                // Check if the object actually changed by comparing names
                if (currentObjectName != _lastHoveredObjectName)
                {
                    // Object changed - announce it immediately
                    MelonLoader.MelonLogger.Msg($"[Accessibility] Hotspot changed to: '{currentObjectName}'");

                    _lastHoveredClickable = currentHovered;
                    _lastHoveredObjectName = currentObjectName;
                    
                    AnnounceClickable(currentHovered, manager);
                }
                // Same object - silently ignore (no logging spam)
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] PowerQuest.Update patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce a clickable object (Hotspot, Character, or Prop)
        /// </summary>
        private static void AnnounceClickable(IQuestClickable clickable, AccessibilityManager manager)
        {
            try
            {
                // Skip GUI elements (buttons, etc.) - they're handled by GuiComponentPatches
                // Check if this is a game object (Hotspot, Character, Prop) vs GUI element
                bool isGameObject = (clickable is Hotspot) || (clickable is Character) || (clickable is Prop);

                if (!isGameObject)
                {
                    // This is probably a GUI Button or other UI element - skip it
                    MelonLoader.MelonLogger.Msg($"[Accessibility] Skipping non-game-object: {clickable.GetType().Name}");
                    return;
                }

                // Localize description to match current game language
                string description = SystemText.Localize(clickable.Description);
                string scriptName = clickable.ScriptName;
                bool isClickable = clickable.Clickable;

                if (string.IsNullOrEmpty(description))
                    description = scriptName;

                if (string.IsNullOrEmpty(description))
                    return;

                // Determine object type
                string objectType = "object";

                if (clickable is Hotspot)
                {
                    objectType = isClickable ? "hotspot" : "scenery";
                }
                else if (clickable is Character)
                {
                    objectType = "character";
                }
                else if (clickable is Prop)
                {
                    objectType = "prop";
                }

                MelonLoader.MelonLogger.Msg($"[Accessibility] Hovering: {description} ({objectType})");

                // IMPORTANT: Use interrupt=true to stop previous speech
                manager.Speak($"{description}, {objectType}", true);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] AnnounceClickable error: {ex.Message}");
            }
        }
    }
}
