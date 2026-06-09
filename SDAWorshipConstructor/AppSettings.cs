using SDAWorshipConstructor.Helpers;
using System;
using System.IO;
using System.Text.Json;

namespace SDAWorshipConstructor
{
    public class AppSettings
    {
        public string Url { get; init; } = "https://localhost";
        public string HymnFolderPath { get; init; } = "C:/hymns";
        public static AppSettings Current { get; } = Load();

        private static AppSettings Load()
        {
            string path = Path.Combine(AppContext.BaseDirectory, Constants.ConfigFile);

            if (!File.Exists(path)) return new AppSettings();

            try
            {
                string json = File.ReadAllText(path);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
            catch
            {
                return new AppSettings();
            }
        }
    }
}
