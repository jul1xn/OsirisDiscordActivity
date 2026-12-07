using System;
using System.IO;
using System.Reflection;

namespace OsirisDiscordActivity.Scripts
{
    public static class SchoolStorage
    {
        private static readonly string SchoolFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            Assembly.GetExecutingAssembly().GetName().Name,
            "school.txt");

        public static void SaveSchool(string schoolSubdomain)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SchoolFilePath));
            File.WriteAllText(SchoolFilePath, schoolSubdomain);
        }

        public static string LoadSchool()
        {
            if (!File.Exists(SchoolFilePath))
                return null;

            return File.ReadAllText(SchoolFilePath).Trim();
        }

        public static void DeleteSchool()
        {
            if (File.Exists(SchoolFilePath))
                File.Delete(SchoolFilePath);
        }
    }
}