using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Reflection;

namespace OsirisDiscordActivity.Scripts
{
    public static class TokenStorage
    {
        private static readonly string TokenFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Assembly.GetExecutingAssembly().GetName().Name,
            "token.dat");

        public static void DeleteToken()
        {
            if (File.Exists(TokenFilePath))
            {
                File.Delete(TokenFilePath);
            }
        }

        public static void SaveToken(string token)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(TokenFilePath));

            byte[] data = Encoding.UTF8.GetBytes(token);
            byte[] encrypted = ProtectedData.Protect(data, null, DataProtectionScope.CurrentUser);
            
            File.WriteAllBytes(TokenFilePath, encrypted);
        }

        public static string LoadToken()
        {
            if (!File.Exists(TokenFilePath))
                return null;

            byte[] encrypted = File.ReadAllBytes(TokenFilePath);
            byte[] decrypted = ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser);

            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
