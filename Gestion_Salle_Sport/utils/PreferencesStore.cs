using System;
using System.IO;
using System.Text.Json;

namespace Gestion_Salle_Sport.utils
{
    public sealed class UserPreferences
    {
        public bool Remember { get; init; }
        public string? Username { get; init; }
        public string? Role { get; init; }
    }

    public static class PreferencesStore
    {
        private static string FolderPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Gestion_Salle_Sport");
        private static string FilePath => Path.Combine(FolderPath, "userprefs.json");

        public static UserPreferences? Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return null;
                var json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<UserPreferences>(json);
            }
            catch
            {
                return null;
            }
        }

        public static void Save(UserPreferences prefs)
        {
            try
            {
                if (!Directory.Exists(FolderPath)) Directory.CreateDirectory(FolderPath);
                var json = JsonSerializer.Serialize(prefs, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(FilePath, json);
            }
            catch
            {
                // ignore write errors (ou logguer)
            }
        }

        public static void Delete()
        {
            try
            {
                if (File.Exists(FilePath)) File.Delete(FilePath);
            }
            catch
            {
                // ignore
            }
        }
    }
}