using MelonLoader;
using HarmonyLib;
using TheDrifterAccessibility.Core;
using UnityEngine;
using System.Reflection;
using PowerScript;
using PowerTools.Quest;

[assembly: MelonInfo(typeof(TheDrifterAccessibility.TheDrifterAccessibilityMod), "The Drifter Accessibility Mod", "1.0.0", "Accessibility Modding Community")]
[assembly: MelonGame("Powerhoof", "The Drifter")]

namespace TheDrifterAccessibility
{
    /// <summary>
    /// Main mod class for The Drifter Accessibility Mod
    /// Provides comprehensive Text-To-Speech and navigation support for blind players
    /// </summary>
    public class TheDrifterAccessibilityMod : MelonMod
    {
        private AccessibilityManager _accessibilityManager;
        private bool _isInitialized = false;

        /// <summary>
        /// Called when the mod is first loaded
        /// </summary>
        public override void OnInitializeMelon()
        {
            MelonLogger.Msg("================================================");
            MelonLogger.Msg("  The Drifter Accessibility Mod");
            MelonLogger.Msg("  Version 1.0.0");
            MelonLogger.Msg("  Making The Drifter accessible for blind players");
            MelonLogger.Msg("================================================");

            try
            {
                // Initialize accessibility manager
                _accessibilityManager = AccessibilityManager.Instance;
                _accessibilityManager.Initialize();

                // Apply Harmony patches
                ApplyHarmonyPatches();

                _isInitialized = true;
                MelonLogger.Msg("[Accessibility] Mod initialized successfully!");
            }
            catch (System.Exception ex)
            {
                MelonLogger.Error($"[Accessibility] Initialization failed: {ex}");
            }
        }

        /// <summary>
        /// Apply all Harmony patches
        /// </summary>
        private void ApplyHarmonyPatches()
        {
            try
            {
                MelonLogger.Msg("[Accessibility] Applying Harmony patches...");

                var harmony = HarmonyInstance;

                // Get all patch classes from this assembly
                var assembly = Assembly.GetExecutingAssembly();

                // Patch count
                int patchCount = 0;

                // Manually patch each class to have better control and logging
                var patchTypes = new[]
                {
                    typeof(Patches.QuestTextPatches),
                    typeof(Patches.GuiSpeechBoxComponentPatches),
                    typeof(Patches.GuiImageDialogPatches), // NEW - Dialog conversation choices
                    typeof(Patches.GuiControllerTopicsPatches), // NEW - Topic wheel navigation
                    typeof(Patches.DialogOptionPatches),
                    typeof(Patches.ButtonPatches),
                    typeof(Patches.LabelPatches),
                    typeof(Patches.SliderPatches),
                    typeof(Patches.TextFieldPatches),
                    typeof(Patches.PowerQuestPatches), // NEW - Centralized hover detection
                    typeof(Patches.InventoryPatches),
                    typeof(Patches.GuiInventoryBarPatches),
                    typeof(Patches.GuiControllerInvPatches),
                    typeof(Patches.InvWheelHoverPatches), // Combining wheel right-stick cycling → interrupt speech
                    typeof(Patches.GuiMenuMainPatches),
                    typeof(Patches.GuiMenuPatches),
                    typeof(Patches.GuiAccessibilityPatches),
                    typeof(Patches.GuiPromptPatches),
                    typeof(Patches.GuiOptionsPatches),
                    typeof(Patches.GuiSavePatches),
                    typeof(Patches.GuiChapterEndPatches), // Chapter end screen (empty, kept for HarmonyPatch registration)
                    typeof(Patches.ChapterTitlePatches), // Chapter title card fade-in → Tolk announcement
                    typeof(Patches.GuiControllerTutePatches), // NEW - Tutorial announcements
                    typeof(Patches.LoadingScreenPatches), // NEW - Loading screen logo announcements
                    typeof(Patches.PCContactsPatches), // NEW - PC Contacts Database navigation (Chapter 4)
                    typeof(Patches.MapPatches),        // Travel map – image-button focus announcements
                };

                foreach (var patchType in patchTypes)
                {
                    try
                    {
                        harmony.PatchAll(patchType);
                        patchCount++;
                        MelonLogger.Msg($"  ✓ Patched: {patchType.Name}");
                    }
                    catch (System.Exception ex)
                    {
                        MelonLogger.Warning($"  ✗ Failed to patch {patchType.Name}: {ex.Message}");
                    }
                }

                MelonLogger.Msg($"[Accessibility] Successfully applied {patchCount} patch classes");
            }
            catch (System.Exception ex)
            {
                MelonLogger.Error($"[Accessibility] Failed to apply Harmony patches: {ex}");
            }
        }

        /// <summary>
        /// Called every frame
        /// </summary>
        public override void OnUpdate()
        {
            if (!_isInitialized)
                return;

            // Check for active inventory changes to announce equipped items
            try
            {
                Patches.InventoryPatches.CheckActiveInventoryChange();
            }
            catch (System.Exception ex)
            {
                MelonLogger.Error($"[Accessibility] OnUpdate error: {ex.Message}");
            }
        }

        /// <summary>
        /// Called when the application quits
        /// </summary>
        public override void OnApplicationQuit()
        {
            MelonLogger.Msg("[Accessibility] Shutting down...");

            try
            {
                _accessibilityManager?.Shutdown();
            }
            catch (System.Exception ex)
            {
                MelonLogger.Error($"[Accessibility] Shutdown error: {ex}");
            }

            MelonLogger.Msg("[Accessibility] Mod unloaded. Goodbye!");
        }

        /// <summary>
        /// Called when a scene is loaded
        /// </summary>
        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (!_isInitialized)
                return;

            try
            {
                // DO NOT announce scene changes or chapters here
                // Chapters are announced by GuiChapterEnd when actually displayed
                // Scene/location changes should be silent - players navigate by hotspots
                
                MelonLogger.Msg($"[Accessibility] Scene loaded: {sceneName} (index: {buildIndex})");
            }
            catch (System.Exception ex)
            {
                MelonLogger.Error($"[Accessibility] OnSceneWasLoaded error: {ex.Message}");
            }
        }

        /// <summary>
        /// Called when preferences are saved
        /// </summary>
        public override void OnPreferencesSaved()
        {
            MelonLogger.Msg("[Accessibility] Preferences saved");
        }

        /// <summary>
        /// Called when preferences are loaded
        /// </summary>
        public override void OnPreferencesLoaded()
        {
            MelonLogger.Msg("[Accessibility] Preferences loaded");
        }
    }
}
