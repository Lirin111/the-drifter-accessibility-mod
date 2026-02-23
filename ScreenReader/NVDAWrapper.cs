using System;
using System.Runtime.InteropServices;

namespace TheDrifterAccessibility.ScreenReader
{
    /// <summary>
    /// Wrapper for NVDA Controller Client Library
    /// Direct communication with NVDA screen reader
    /// </summary>
    public static class NVDAWrapper
    {
        private const string DllName32 = "nvdaControllerClient32.dll";
        private const string DllName64 = "nvdaControllerClient64.dll";

        // Use 64-bit by default on 64-bit systems
        private static readonly string DllName = Environment.Is64BitProcess ? DllName64 : DllName32;

        #region DLL Imports

        [DllImport(DllName32, EntryPoint = "nvdaController_testIfRunning", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvdaController_testIfRunning32();

        [DllImport(DllName64, EntryPoint = "nvdaController_testIfRunning", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvdaController_testIfRunning64();

        [DllImport(DllName32, EntryPoint = "nvdaController_speakText", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvdaController_speakText32([MarshalAs(UnmanagedType.LPWStr)] string text);

        [DllImport(DllName64, EntryPoint = "nvdaController_speakText", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvdaController_speakText64([MarshalAs(UnmanagedType.LPWStr)] string text);

        [DllImport(DllName32, EntryPoint = "nvdaController_cancelSpeech", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvdaController_cancelSpeech32();

        [DllImport(DllName64, EntryPoint = "nvdaController_cancelSpeech", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvdaController_cancelSpeech64();

        [DllImport(DllName32, EntryPoint = "nvdaController_brailleMessage", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvdaController_brailleMessage32([MarshalAs(UnmanagedType.LPWStr)] string message);

        [DllImport(DllName64, EntryPoint = "nvdaController_brailleMessage", CallingConvention = CallingConvention.Cdecl)]
        private static extern int nvdaController_brailleMessage64([MarshalAs(UnmanagedType.LPWStr)] string message);

        #endregion

        #region Public API

        private static bool? _isRunning = null;

        /// <summary>
        /// Error codes returned by NVDA functions
        /// </summary>
        private const int ERROR_SUCCESS = 0;

        /// <summary>
        /// Test if NVDA is currently running
        /// </summary>
        public static bool IsRunning
        {
            get
            {
                try
                {
                    int result = Environment.Is64BitProcess
                        ? nvdaController_testIfRunning64()
                        : nvdaController_testIfRunning32();
                    _isRunning = (result == ERROR_SUCCESS);
                    return _isRunning.Value;
                }
                catch (Exception ex)
                {
                    MelonLoader.MelonLogger.Warning($"[Accessibility] NVDA detection failed: {ex.Message}");
                    _isRunning = false;
                    return false;
                }
            }
        }

        /// <summary>
        /// Speak text using NVDA
        /// </summary>
        /// <param name="text">Text to speak</param>
        /// <returns>True if successful</returns>
        public static bool Speak(string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            try
            {
                int result = Environment.Is64BitProcess
                    ? nvdaController_speakText64(text)
                    : nvdaController_speakText32(text);
                return result == ERROR_SUCCESS;
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] NVDA Speak failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Cancel current speech
        /// </summary>
        /// <returns>True if successful</returns>
        public static bool CancelSpeech()
        {
            try
            {
                int result = Environment.Is64BitProcess
                    ? nvdaController_cancelSpeech64()
                    : nvdaController_cancelSpeech32();
                return result == ERROR_SUCCESS;
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] NVDA CancelSpeech failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Cancel current speech and immediately speak new text (atomic operation)
        /// This prevents NVDA from queuing - used for interrupting announcements
        /// </summary>
        /// <param name="text">Text to speak</param>
        /// <returns>True if successful</returns>
        public static bool SpeakWithInterrupt(string text)
        {
            if (string.IsNullOrEmpty(text))
                return false;

            try
            {
                // Cancel first
                int cancelResult = Environment.Is64BitProcess
                    ? nvdaController_cancelSpeech64()
                    : nvdaController_cancelSpeech32();
                
                // Then immediately speak - this ensures no queuing
                int speakResult = Environment.Is64BitProcess
                    ? nvdaController_speakText64(text)
                    : nvdaController_speakText32(text);
                    
                return speakResult == ERROR_SUCCESS;
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] NVDA SpeakWithInterrupt failed: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Display a message on a braille display
        /// </summary>
        /// <param name="message">Message to display</param>
        /// <returns>True if successful</returns>
        public static bool BrailleMessage(string message)
        {
            if (string.IsNullOrEmpty(message))
                return false;

            try
            {
                int result = Environment.Is64BitProcess
                    ? nvdaController_brailleMessage64(message)
                    : nvdaController_brailleMessage32(message);
                return result == ERROR_SUCCESS;
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Error($"[Accessibility] NVDA BrailleMessage failed: {ex.Message}");
                return false;
            }
        }

        #endregion
    }
}
