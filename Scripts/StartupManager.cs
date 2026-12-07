using Microsoft.Win32;
using System;
using System.Windows.Forms;

namespace OsirisDiscordActivity.Scripts
{
    internal static class StartupManager
    {
        private const string RegistryKeyPath =
            @"Software\Microsoft\Windows\CurrentVersion\Run";

        private const string RegistryValueName =
            "OsirisDiscordActivity";

        public static bool IsEnabled
        {
            get
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryKeyPath))
                {
                    return key?.GetValue(RegistryValueName) != null;
                }
            }
        }

        public static void SetEnabled(bool enabled)
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(
                RegistryKeyPath,
                writable: true))
            {
                if (key == null)
                    return;

                if (enabled)
                {
                    string executablePath = Application.ExecutablePath;
                    key.SetValue(RegistryValueName, $"\"{executablePath}\" --startup");
                }
                else
                {
                    key.DeleteValue(RegistryValueName, throwOnMissingValue: false);
                }
            }
        }
    }
}