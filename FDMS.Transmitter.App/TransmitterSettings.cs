using System.IO;
using System.Text.Json;

namespace FDMS.Transmitter.App
{
    internal class TransmitterSettings
    {
        // Default value, used if appsettins.json is missing
        public string ServerIp { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 5000;
        public int FaultInjectionEveryN { get; set; } = 0;

        public string LoadWarning { get; set; } = string.Empty;
        public static TransmitterSettings Load(string path)
        {
            TransmitterSettings settings = new TransmitterSettings();

            if (File.Exists(path))
            {
                try
                {
                    string json = File.ReadAllText(path);
                    TransmitterSettings? loaded = JsonSerializer.Deserialize<TransmitterSettings>(json);

                    if (loaded != null)
                    {
                        settings = loaded;
                    }
                }
                catch (JsonException)
                {
                    // Badly written file: keep the default settings
                }
                catch (IOException)
                {
                    // File could not be read: keep the default settings
                }
            }

            return settings;
        }
    }
}
