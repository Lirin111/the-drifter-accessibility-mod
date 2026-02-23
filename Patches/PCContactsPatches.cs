using HarmonyLib;
using System;
using System.Reflection;
using TheDrifterAccessibility.Core;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for PC Contacts Database navigation (Chapter 4 - Newspaper Office)
    /// Announces letter selection, contact names, phone numbers, and addresses
    /// </summary>
    [HarmonyPatch(typeof(RoomPaperPC))]
    public static class PCContactsPatches
    {
        private static long _lastAnnouncementTime = 0;
        private const int ANNOUNCEMENT_COOLDOWN_MS = 100;
        
        private static char _lastAnnouncedLetter = '\0';
        private static int _lastAnnouncedContactIndex = -1;

        /// <summary>
        /// Announce letter selection and contact count
        /// </summary>
        [HarmonyPatch("SelectLetter")]
        [HarmonyPostfix]
        public static void SelectLetter_Postfix(RoomPaperPC __instance, char letter)
        {
            try
            {
                // Rate limiting
                long currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (currentTime - _lastAnnouncementTime < ANNOUNCEMENT_COOLDOWN_MS)
                {
                    return;
                }

                // Don't re-announce same letter
                if (letter == _lastAnnouncedLetter)
                {
                    return;
                }

                // Get the contacts component using reflection
                var contactsField = typeof(RoomPaperPC).GetField("m_contacts", 
                    BindingFlags.NonPublic | BindingFlags.Instance);
                    
                if (contactsField == null)
                {
                    MelonLoader.MelonLogger.Warning("[Accessibility] Could not find m_contacts field in RoomPaperPC");
                    return;
                }

                var contacts = contactsField.GetValue(__instance);
                if (contacts == null)
                {
                    return;
                }

                // Get CurrentList property
                var currentListProperty = contacts.GetType().GetProperty("CurrentList");
                if (currentListProperty == null)
                {
                    return;
                }

                var currentList = currentListProperty.GetValue(contacts) as System.Collections.IList;
                if (currentList == null)
                {
                    return;
                }

                int contactCount = currentList.Count;
                
                string announcement;
                if (contactCount == 0)
                {
                    announcement = $"Letter {letter} - No contacts";
                }
                else if (contactCount == 1)
                {
                    announcement = $"Letter {letter} - 1 contact";
                }
                else
                {
                    announcement = $"Letter {letter} - {contactCount} contacts";
                }

                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                manager.Speak(announcement, true);
                
                _lastAnnouncedLetter = letter;
                _lastAnnouncementTime = currentTime;
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] SelectLetter patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce selected contact details (name, phone, address)
        /// </summary>
        [HarmonyPatch("SelectEntry", new Type[] { typeof(int) })]
        [HarmonyPostfix]
        public static void SelectEntry_Postfix(RoomPaperPC __instance, int selected)
        {
            try
            {
                // Rate limiting
                long currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (currentTime - _lastAnnouncementTime < ANNOUNCEMENT_COOLDOWN_MS)
                {
                    return;
                }

                // Don't re-announce same contact
                if (selected == _lastAnnouncedContactIndex)
                {
                    return;
                }

                // Get the contacts component
                var contactsField = typeof(RoomPaperPC).GetField("m_contacts", 
                    BindingFlags.NonPublic | BindingFlags.Instance);
                    
                if (contactsField == null)
                {
                    return;
                }

                var contacts = contactsField.GetValue(__instance);
                if (contacts == null)
                {
                    return;
                }

                // Get CurrentContact property
                var currentContactProperty = contacts.GetType().GetProperty("CurrentContact");
                if (currentContactProperty == null)
                {
                    return;
                }

                var currentContact = currentContactProperty.GetValue(contacts);
                if (currentContact == null)
                {
                    return;
                }

                // Get contact properties using reflection
                var contactType = currentContact.GetType();
                var firstField = contactType.GetField("first");
                var secondField = contactType.GetField("second");
                var phoneField = contactType.GetField("phone");
                var streetField = contactType.GetField("street");
                var cityField = contactType.GetField("city");

                if (firstField == null || secondField == null || phoneField == null || 
                    streetField == null || cityField == null)
                {
                    return;
                }

                string firstName = firstField.GetValue(currentContact) as string;
                string lastName = secondField.GetValue(currentContact) as string;
                string phone = phoneField.GetValue(currentContact) as string;
                string street = streetField.GetValue(currentContact) as string;
                string city = cityField.GetValue(currentContact) as string;

                // Build announcement with all contact details
                string announcement = $"{firstName} {lastName}, Phone: {phone}, Address: {street}, {city}";

                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                manager.Speak(announcement, true);
                
                _lastAnnouncedContactIndex = selected;
                _lastAnnouncementTime = currentTime;
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] SelectEntry patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce boundary feedback when reaching start of list
        /// </summary>
        [HarmonyPatch("PrevEntry")]
        [HarmonyPostfix]
        public static void PrevEntry_Postfix(RoomPaperPC __instance)
        {
            try
            {
                var selectedField = typeof(RoomPaperPC).GetField("m_selected", 
                    BindingFlags.NonPublic | BindingFlags.Instance);
                    
                if (selectedField == null)
                {
                    return;
                }

                int selected = (int)selectedField.GetValue(__instance);
                
                // If at start of list
                if (selected == 0)
                {
                    // Get current list to check if there are entries
                    var contactsField = typeof(RoomPaperPC).GetField("m_contacts", 
                        BindingFlags.NonPublic | BindingFlags.Instance);
                        
                    if (contactsField == null)
                    {
                        return;
                    }

                    var contacts = contactsField.GetValue(__instance);
                    if (contacts == null)
                    {
                        return;
                    }

                    var currentListProperty = contacts.GetType().GetProperty("CurrentList");
                    if (currentListProperty == null)
                    {
                        return;
                    }

                    var currentList = currentListProperty.GetValue(contacts) as System.Collections.IList;
                    if (currentList != null && currentList.Count > 0)
                    {
                        long currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                        if (currentTime - _lastAnnouncementTime >= 500) // Longer cooldown for boundary
                        {
                            var manager = AccessibilityManager.Instance;
                            if (manager.IsScreenReaderActive())
                            {
                                manager.Speak("Start of list", false);
                            }
                            _lastAnnouncementTime = currentTime;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] PrevEntry patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Announce boundary feedback when reaching end of list
        /// </summary>
        [HarmonyPatch("NextEntry")]
        [HarmonyPostfix]
        public static void NextEntry_Postfix(RoomPaperPC __instance)
        {
            try
            {
                var selectedField = typeof(RoomPaperPC).GetField("m_selected", 
                    BindingFlags.NonPublic | BindingFlags.Instance);
                var contactsField = typeof(RoomPaperPC).GetField("m_contacts", 
                    BindingFlags.NonPublic | BindingFlags.Instance);
                    
                if (selectedField == null || contactsField == null)
                {
                    return;
                }

                int selected = (int)selectedField.GetValue(__instance);
                var contacts = contactsField.GetValue(__instance);
                
                if (contacts == null)
                {
                    return;
                }

                var currentListProperty = contacts.GetType().GetProperty("CurrentList");
                if (currentListProperty == null)
                {
                    return;
                }

                var currentList = currentListProperty.GetValue(contacts) as System.Collections.IList;
                if (currentList == null)
                {
                    return;
                }

                // If at end of list
                if (selected >= currentList.Count - 1 && currentList.Count > 0)
                {
                    long currentTime = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                    if (currentTime - _lastAnnouncementTime >= 500) // Longer cooldown for boundary
                    {
                        var manager = AccessibilityManager.Instance;
                        if (manager.IsScreenReaderActive())
                        {
                            manager.Speak("End of list", false);
                        }
                        _lastAnnouncementTime = currentTime;
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] NextEntry patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Reset tracking when entering PC screen
        /// </summary>
        [HarmonyPatch("OnEnterRoom")]
        [HarmonyPostfix]
        public static void OnEnterRoom_Postfix()
        {
            try
            {
                // Reset tracking state when entering the PC room
                _lastAnnouncedLetter = '\0';
                _lastAnnouncedContactIndex = -1;
                _lastAnnouncementTime = 0;
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] OnEnterRoom patch error: {ex.Message}");
            }
        }
    }
}
