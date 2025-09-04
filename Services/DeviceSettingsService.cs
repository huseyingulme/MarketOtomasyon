using System.Text.Json;

namespace MarketOtomasyon.Services
{
    public class DeviceSettings
    {
        public string PortName { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public int ReadTimeoutMs { get; set; } = 5000;
    }

    public static class DeviceSettingsService
    {
        private static readonly string SettingsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "device-settings.json");

        public static DeviceSettings Load()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var json = File.ReadAllText(SettingsPath);
                    var settings = JsonSerializer.Deserialize<DeviceSettings>(json);
                    if (settings != null) return settings;
                }
            }
            catch { }

            return new DeviceSettings();
        }

        public static void Save(DeviceSettings settings)
        {
            var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsPath, json);
        }
    }
}


