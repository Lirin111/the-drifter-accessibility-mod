using System;
using System.Runtime.InteropServices;

namespace TheDrifterAccessibility.ScreenReader
{
    /// <summary>
    /// Wrapper for Tolk library - Screen reader abstraction layer
    /// Supports JAWS, NVDA, Window-Eyes, SuperNova, System Access, ZoomText, and SAPI
    /// </summary>
    public static class TolkWrapper
    {
        private const string DllName = "Tolk.dll";

        #region DLL Imports

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern void Tolk_Load();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        private static extern void Tolk_Unload();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Tolk_IsLoaded();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.LPWStr)]
        private static extern string Tolk_DetectScreenReader();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Tolk_HasSpeech();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Tolk_HasBraille();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Tolk_Output(
            [MarshalAs(UnmanagedType.LPWStr)] string text,
            [MarshalAs(UnmanagedType.Bool)] bool interrupt);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Tolk_Speak(
            [MarshalAs(UnmanagedType.LPWStr)] string text,
            [MarshalAs(UnmanagedType.Bool)] bool interrupt);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Tolk_Braille(
            [MarshalAs(UnmanagedType.LPWStr)] string text);

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Tolk_IsSpeaking();

        [DllImport(DllName, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool Tolk_Silence();

        #endregion

        #region Public API

        private static bool _isInitialized = false;
        private static string _detectedScreenReader = null;

        /// <summary>
        /// Initialize the Tolk library
        /// </summary>
        public static bool Initialize()
        {
            try
            {
                if (_isInitialized)
                {
                    MelonLoader.MelonLogger.Msg("[Accessibility] Tolk already initialized");
                    return true;
                }

                MelonLoader.MelonLogger.Msg("[Accessibility] Calling Tolk_Load()...");
                Tolk_Load();

                MelonLoader.MelonLogger.Msg("[Accessibility] Checking if Tolk loaded...");
                _isInitialized = Tolk_IsLoaded();

                if (_isInitialized)
                {
                    MelonLoader.MelonLogger.Msg("[Accessibility] Tolk loaded successfully, detecting screen reader...");
                    _detectedScreenReader = Tolk_DetectScreenReader();
                    MelonLoader.MelonLogger.Msg($"[Accessibility] Tolk initialized. Detected: {_detectedScreenReader ?? "None"}");
                }
                else
                {
                    MelonLoader.MelonLogger.Warning("[Accessibility] Tolk failed to load - IsLoaded() returned false");
                }

                return _isInitialized;
            }
            catch (DllNotFoundException dllEx)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Tolk.dll not found: {dllEx.Message}");
                return false;
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Tolk initialization failed: {ex.GetType().Name} - {ex.Message}");
                MelonLoader.MelonLogger.Error($"[Accessibility] Stack: {ex.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Shutdown the Tolk library
        /// </summary>
        public static void Shutdown()
        {
            if (_isInitialized)
            {
                try
                {
                    Tolk_Unload();
                    _isInitialized = false;
                    MelonLoader.MelonLogger.Msg("[Accessibility] Tolk shutdown");
                }
                catch (Exception ex)
                {
                    MelonLoader.MelonLogger.Error($"[Accessibility] Tolk shutdown failed: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Check if Tolk is loaded and a screen reader is available
        /// </summary>
        public static bool IsActive => _isInitialized && HasSpeech;

        /// <summary>
        /// Get the name of the detected screen reader
        /// </summary>
        public static string DetectedScreenReader => _detectedScreenReader;

        /// <summary>
        /// Check if speech output is available
        /// </summary>
        public static bool HasSpeech
        {
            get
            {
                try
                {
                    return _isInitialized && Tolk_HasSpeech();
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Check if braille output is available
        /// </summary>
        public static bool HasBraille
        {
            get
            {
                try
                {
                    return _isInitialized && Tolk_HasBraille();
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Output text to both speech and braille
        /// </summary>
        /// <param name="text">Text to output</param>
        /// <param name="interrupt">Whether to interrupt current speech</param>
        public static void Output(string text, bool interrupt = false)
        {
            if (!_isInitialized || string.IsNullOrEmpty(text))
                return;

            try
            {
                Tolk_Output(text, interrupt);
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Tolk Output failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Speak text (speech only, no braille)
        /// </summary>
        /// <param name="text">Text to speak</param>
        /// <param name="interrupt">Whether to interrupt current speech</param>
        public static void Speak(string text, bool interrupt = false)
        {
            if (!_isInitialized || string.IsNullOrEmpty(text))
                return;

            try
            {
                Tolk_Speak(text, interrupt);
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Tolk Speak failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Output to braille display (braille only, no speech)
        /// </summary>
        /// <param name="text">Text to display</param>
        public static void Braille(string text)
        {
            if (!_isInitialized || string.IsNullOrEmpty(text))
                return;

            try
            {
                Tolk_Braille(text);
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Tolk Braille failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Check if the screen reader is currently speaking
        /// </summary>
        public static bool IsSpeaking
        {
            get
            {
                try
                {
                    return _isInitialized && Tolk_IsSpeaking();
                }
                catch
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Stop current speech output
        /// </summary>
        public static void Silence()
        {
            if (!_isInitialized)
                return;

            try
            {
                Tolk_Silence();
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] Tolk Silence failed: {ex.Message}");
            }
        }

        #endregion
    }
}
