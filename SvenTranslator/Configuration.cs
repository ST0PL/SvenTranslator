using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SvenTranslator
{
    class Configuration
    {
        public string HardwareLibrary { get; set; } = null!;

        public string ClientMessageBufferOffset { get; set; } = null!;
        public string WriteClientBufferOffset { get; set; } = null!;
        public string CheckMessageOffset { get; set; } = null!;

        [JsonIgnore]
        public IntPtr ClientMessageBufferPtr { get; set; }
        [JsonIgnore]
        public IntPtr WriteClientBufferPtr { get; set; }
        [JsonIgnore]
        public IntPtr CheckMessagePtr { get; set; }

        [JsonConstructor]
        private Configuration() { }

        public static Configuration Config { get; set; } = null!;


        public Configuration(string hardwareLib,
            int clientMessageBufferOffset,
            int writeClientBufferOffset,
            int checkMessageOffset)
        {
            HardwareLibrary = hardwareLib;
            ClientMessageBufferOffset = clientMessageBufferOffset.ToString();
            WriteClientBufferOffset = writeClientBufferOffset.ToString();
            CheckMessageOffset = checkMessageOffset.ToString();
        }


        public static async Task InitAsync(string fileName)
        {
            using var fs = new FileStream(fileName, FileMode.OpenOrCreate);

            try
            {
                Config = (await JsonSerializer.DeserializeAsync<Configuration>(fs))!;
            }
            catch(JsonException) { }

            if (Config == null)
            {
                Config = new Configuration("hw.dll", 0, 0, 0);
                await SaveAsync(fileName, Config, fs);
            }

            IntPtr baseAddr = Native.GetModuleHandle(Config.HardwareLibrary);

            Config.ClientMessageBufferPtr = IntPtr.Add(baseAddr, Convert.ToInt32(Config.ClientMessageBufferOffset, 16));
            Config.WriteClientBufferPtr = IntPtr.Add(baseAddr, Convert.ToInt32(Config.WriteClientBufferOffset, 16));
            Config.CheckMessagePtr = IntPtr.Add(baseAddr, Convert.ToInt32(Config.CheckMessageOffset, 16));
        }

        public static async Task SaveAsync(string fileName, Configuration config, FileStream? fileStream = null)
        {
            using var fs = fileStream ?? new FileStream(fileName, FileMode.Create);
            await JsonSerializer.SerializeAsync(fs, config);
        }
    }
}
