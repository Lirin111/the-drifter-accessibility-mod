using HarmonyLib;
using TheDrifterAccessibility.Core;

namespace TheDrifterAccessibility.Patches
{
    /// <summary>
    /// Patches for LoadingScreen - announce logos as they appear
    /// </summary>
    [HarmonyPatch(typeof(LoadingScreen))]
    public static class LoadingScreenPatches
    {
        private static int _lastAnnouncedLogo = -1;

        /// <summary>
        /// Announce logo after it appears on screen
        /// </summary>
        [HarmonyPatch("SetState")]
        [HarmonyPostfix]
        public static void SetState_Postfix(LoadingScreen __instance, ref int ___m_logo, System.Collections.Generic.List<LoadingScreen.Logo> ___m_logos)
        {
            try
            {
                var manager = AccessibilityManager.Instance;
                if (!manager.IsScreenReaderActive())
                    return;

                // By now, m_logo has been incremented and the sprite is visible
                int currentLogo = ___m_logo;
                
                if (currentLogo >= 0 && currentLogo < ___m_logos.Count && currentLogo != _lastAnnouncedLogo)
                {
                    _lastAnnouncedLogo = currentLogo;
                    
                    // Get the logo sprite name
                    var logo = ___m_logos[currentLogo];
                    if (logo != null && logo.m_sprite != null)
                    {
                        string logoName = logo.m_sprite.name;
                        
                        // Clean up logo name for clear announcement
                        // Remove "logo" prefix or suffix (case insensitive)
                        logoName = System.Text.RegularExpressions.Regex.Replace(logoName, @"^logo[-_]?|[-_]?logo$", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                        
                        // Remove common suffixes (HD, numbers, single letters)
                        logoName = System.Text.RegularExpressions.Regex.Replace(logoName, @"[-_](Hd|HD|hd|\d+|[A-Z])$", "");
                        
                        // Replace separators with spaces
                        logoName = logoName.Replace("_", " ").Replace("-", " ");
                        
                        // Clean up multiple spaces
                        logoName = System.Text.RegularExpressions.Regex.Replace(logoName, @"\s+", " ").Trim();
                        
                        // Title case
                        logoName = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(logoName.ToLower());
                        
                        MelonLoader.MelonLogger.Msg($"[LOADING] Showing logo: {logoName}");
                        manager.Speak(logoName, true);
                    }
                }
            }
            catch (System.Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[LOADING] LoadingScreen.SetState patch error: {ex.Message}");
            }
        }

        /// <summary>
        /// Reset logo tracking when loading screen starts
        /// </summary>
        [HarmonyPatch("Start")]
        [HarmonyPrefix]
        public static void Start_Prefix()
        {
            _lastAnnouncedLogo = -1;
        }
    }
}
