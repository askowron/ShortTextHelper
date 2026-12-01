using Microsoft.Win32;
using System;
using System.Windows.Forms;

namespace ShortTextHelper.Classes
{
    /// <summary>
    /// "Start with Windows": a Run entry for the current user (HKCU), which needs no administrator rights.
    /// Installers up to 26.12.1 wrote the entry for all users (HKLM, 32-bit view); it is detected and
    /// removed when possible, but that needs administrator rights.
    /// </summary>
    static class Autostart
    {
        private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string ValueName = "ShortTextHelper";

        public static bool IsEnabled()
        {
            return HasValue(RegistryHive.CurrentUser, RegistryView.Default)
                || HasValue(RegistryHive.LocalMachine, RegistryView.Registry32)
                || HasValue(RegistryHive.LocalMachine, RegistryView.Registry64);
        }

        /// <exception cref="InvalidOperationException">The all-users entry exists and cannot be removed without administrator rights</exception>
        public static void SetEnabled(bool enabled)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey))
            {
                if (enabled)
                    key.SetValue(ValueName, "\"" + Application.ExecutablePath + "\"");
                else
                    key.DeleteValue(ValueName, false);
            }

            if (!enabled)
            {
                try
                {
                    DeleteMachineValue(RegistryView.Registry32);
                    DeleteMachineValue(RegistryView.Registry64);
                }
                catch (Exception exc) when (exc is UnauthorizedAccessException || exc is System.Security.SecurityException)
                {
                    throw new InvalidOperationException(Strings.AutostartAllUsers, exc);
                }
            }
        }

        private static bool HasValue(RegistryHive hive, RegistryView view)
        {
            try
            {
                using (RegistryKey root = RegistryKey.OpenBaseKey(hive, view))
                using (RegistryKey key = root.OpenSubKey(RunKey))
                    return key?.GetValue(ValueName) != null;
            }
            catch
            {
                return false;
            }
        }

        private static void DeleteMachineValue(RegistryView view)
        {
            if (!HasValue(RegistryHive.LocalMachine, view)) return;

            using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
            using (RegistryKey key = root.OpenSubKey(RunKey, true))
                key?.DeleteValue(ValueName, false);
        }
    }
}
