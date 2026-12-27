using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Services
{
    // settings.json okuma ve yazma işlemleri
    public static class SettingsService
    {
        public const string SettingsFileName = "settings.json";

        public static string SettingsPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName); }
        }

        public static AppSettings Load()
        {
            try
            {
                if (!File.Exists(SettingsPath))
                {
                    var defaults = new AppSettings();
                    TrySaveQuietly(defaults);
                    return defaults;
                }

                byte[] jsonBytes = File.ReadAllBytes(SettingsPath);
                if (jsonBytes.Length == 0)
                {
                    var defaults = new AppSettings();
                    TrySaveQuietly(defaults);
                    return defaults;
                }

                int offset = (jsonBytes.Length >= 3 &&
                              jsonBytes[0] == 0xEF &&
                              jsonBytes[1] == 0xBB &&
                              jsonBytes[2] == 0xBF) ? 3 : 0;

                using (var stream = new MemoryStream(jsonBytes, offset, jsonBytes.Length - offset))
                {
                    var serializer = new DataContractJsonSerializer(typeof(AppSettings));
                    var loaded = serializer.ReadObject(stream) as AppSettings;
                    if (loaded == null)
                    {
                        loaded = new AppSettings();
                    }
                    if (loaded.LastUsername == null)
                    {
                        loaded.LastUsername = "";
                    }
                    return loaded;
                }
            }
            catch
            {
                // Dosya bozuksa varsayılan ayarlara dön
                var fallback = new AppSettings();
                TrySaveQuietly(fallback);
                return fallback;
            }
        }

        public static void Save(AppSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException("settings");
            }

            var serializer = new DataContractJsonSerializer(typeof(AppSettings));
            using (var fileStream = new FileStream(SettingsPath, FileMode.Create, FileAccess.Write, FileShare.Read))
            using (XmlDictionaryWriter writer = JsonReaderWriterFactory.CreateJsonWriter(
                fileStream, Encoding.UTF8, ownsStream: false, indent: true, indentChars: "  "))
            {
                serializer.WriteObject(writer, settings);
                writer.Flush();
            }
        }

        private static void TrySaveQuietly(AppSettings settings)
        {
            try
            {
                Save(settings);
            }
            catch
            {
            }
        }
    }
}
