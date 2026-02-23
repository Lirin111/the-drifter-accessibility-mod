using HarmonyLib;
using PowerTools.Quest;
using TheDrifterAccessibility.Core;
using TheDrifterAccessibility.ScreenReader;
using System.Collections.Generic;
using PowerTools;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for Inventory - items player can collect and use
    /// </summary>
    [HarmonyPatch(typeof(Inventory))]
    public static class InventoryPatches
    {
        private static Inventory _lastHoveredItem = null;
        private static Inventory _lastActiveItem = null;

        /// <summary>
        /// Announce when item is added to inventory
        /// </summary>
        [HarmonyPatch("OnAddToInventory")]
        [HarmonyPostfix]
        public static void OnAddToInventory_Postfix(Inventory __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                string itemName = __instance.Description;
                manager.Speak($"Picked up {itemName}", false);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Inventory.OnAddToInventory patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce when item is removed from inventory
        /// </summary>
        [HarmonyPatch("OnRemoveFromInventory")]
        [HarmonyPostfix]
        public static void OnRemoveFromInventory_Postfix(Inventory __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Localize item name to match current game language
                string itemName = SystemText.Localize(__instance.Description);
                manager.Speak($"Removed {itemName}", false);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Inventory.OnRemoveFromInventory patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce inventory item when mouse enters
        /// </summary>
        [HarmonyPatch("OnMouseEnter")]
        [HarmonyPostfix]
        public static void OnMouseEnter_Postfix(Inventory __instance)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // Avoid repeating same item
                if (_lastHoveredItem == __instance)
                    return;

                _lastHoveredItem = __instance;

                // Localize item name to match current game language
                string itemName = SystemText.Localize(__instance.Description);
                manager.AnnounceInventoryItem(itemName);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Inventory.OnMouseEnter patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Clear last hovered when mouse exits
        /// </summary>
        [HarmonyPatch("OnMouseExit")]
        [HarmonyPostfix]
        public static void OnMouseExit_Postfix(Inventory __instance)
        {
            try
            {
                if (_lastHoveredItem == __instance)
                {
                    _lastHoveredItem = null;
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Inventory.OnMouseExit patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Check for active inventory changes each frame
        /// </summary>
        public static void CheckActiveInventoryChange()
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                var player = Systems.Quest.Player;
                if (player != null)
                {
                    var activeItem = player.ActiveInventory as Inventory;
                    if (activeItem != _lastActiveItem)
                    {
                        _lastActiveItem = activeItem;
                        
                        // CRITICAL: Don't interrupt dialogue or narration with inventory changes
                        // Check if character is currently talking or dialogue is active
                        var powerQuest = PowerQuest.Get;
                        bool shouldBlock = false;
                        
                        try
                        {
                            // Check if any character is talking
                            var characters = powerQuest.GetCharacters_SaveFlagNotDirtied();
                            if (characters != null)
                            {
                                foreach (var character in characters)
                                {
                                    if (character != null && character.Talking)
                                    {
                                        shouldBlock = true;
                                        MelonLoader.MelonLogger.Msg($"[INVENTORY] Item change blocked - character talking");
                                        break;
                                    }
                                }
                            }
                        }
                        catch { }
                        
                        // If dialogue/narration is active, skip inventory announcements
                        if (shouldBlock)
                            return;
                        
                        if (activeItem != null)
                        {
                            // Localize item name to match current game language
                            string itemName = !string.IsNullOrEmpty(activeItem.Description) 
                                ? SystemText.Localize(activeItem.Description) 
                                : activeItem.ScriptName;
                            // interrupt=true so cycling quickly cancels the previous item name
                            manager.Speak($"Equipped: {itemName}", true);
                            MelonLoader.MelonLogger.Msg($"[INVENTORY] Equipped: {itemName}");
                        }
                        else
                        {
                            // interrupt=true so cancelling item selection is announced immediately
                            manager.Speak("No item equipped", true);
                            MelonLoader.MelonLogger.Msg("[INVENTORY] No item equipped");
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] CheckActiveInventoryChange error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for GuiInventoryBar - inventory display UI
    /// </summary>
    [HarmonyPatch(typeof(GuiInventoryBar))]
    public static class GuiInventoryBarPatches
    {
        /// <summary>
        /// Announce when inventory bar is shown with inventory count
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

                // Get inventory count
                try
                {
                    var player = Systems.Quest.Player;
                    if (player != null)
                    {
                        float itemCount = player.GetInventoryItemCount();
                        if (itemCount > 0)
                        {
                            manager.Speak($"Inventory: {(int)itemCount} items. Use left stick or D-pad to navigate.", true);
                        }
                        else
                        {
                            manager.Speak("Inventory is empty.", true);
                        }
                    }
                    else
                    {
                        manager.Speak("Inventory opened. Use left stick or D-pad to navigate items.", true);
                    }
                }
                catch (System.Exception ex)
                {
                    MelonLoader.MelonLogger.Msg($"[INVENTORY] Could not get item count: {ex.Message}");
                    manager.Speak("Inventory opened. Use left stick or D-pad to navigate items.", true);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiInventoryBar.OnShow patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches for GuiControllerInv - controller-based inventory
    /// </summary>
    [HarmonyPatch(typeof(GuiControllerInv))]
    public static class GuiControllerInvPatches
    {
        /// <summary>
        /// Announce when inventory is shown for controller with inventory count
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

                // Get inventory count
                try
                {
                    var player = Systems.Quest.Player;
                    if (player != null)
                    {
                        float itemCount = player.GetInventoryItemCount();
                        if (itemCount > 0)
                        {
                            manager.Speak($"Inventory: {(int)itemCount} items. Use left trigger or right trigger to cycle items.", true);
                        }
                        else
                        {
                            manager.Speak("Inventory is empty.", true);
                        }
                    }
                    else
                    {
                        manager.Speak("Inventory. Use left trigger or right trigger to cycle items.", true);
                    }
                }
                catch (System.Exception ex)
                {
                    MelonLoader.MelonLogger.Msg($"[INVENTORY] Could not get item count: {ex.Message}");
                    manager.Speak("Inventory. Use left trigger or right trigger to cycle items.", true);
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] GuiControllerInv.OnShow patch error: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Patches PowerQuest.SetMouseOverClickableOverride to announce item-combining wheel
    /// hover changes (right stick cycling) with interrupt so speech never queues.
    /// </summary>
    [HarmonyPatch(typeof(PowerQuest), "SetMouseOverClickableOverride")]
    public static class InvWheelHoverPatches
    {
        private static IQuestClickable _lastWheelHover = null;

        [HarmonyPrefix]
        public static void SetMouseOverClickableOverride_Prefix(IQuestClickable clickable)
        {
            try
            {
                // Reset tracking when wheel closes
                if (clickable == null)
                {
                    _lastWheelHover = null;
                    return;
                }

                // Only handle Inventory items (the combining wheel)
                if (!(clickable is Inventory inv))
                    return;

                // Only speak when the highlighted item actually changes
                if (clickable == _lastWheelHover)
                    return;

                _lastWheelHover = clickable;

                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                string itemName = SystemText.Localize(inv.Description);
                MelonLoader.MelonLogger.Msg($"[INV-WHEEL] Highlighted: {itemName}");

                // Bypass manager.Speak() to avoid deduplication blocking.
                // Call NVDA directly with interrupt — same pattern as ChapterTitlePatches.
                NVDAWrapper.SpeakWithInterrupt(itemName);
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] InvWheelHover patch error: {ex.Message}");
            }
        }
    }
}
