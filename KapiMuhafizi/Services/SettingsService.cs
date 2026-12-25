using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Xml;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Services
{
    /// <summary>
    /// Uygulama klasöründeki settings.json dosyasını DataContractJsonSerializer ile okur ve yazar.
    /// Dosya eksik ya da bozuksa çökmeden varsayılan ayarlara döner.
    /// </summary>
    public static class SettingsService
    {
        public const string SettingsFileName = "settings.json";

        public static string SettingsPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SettingsFileName); }
        }

        /// <summary>
        /// Ayarları settings.json dosyasından okur. Dosya yoksa veya bozuksa varsayılanları oluşturur.
        /// </summary>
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

                // UTF-8 BOM varsa atla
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
                // Dosya bozuksa çökmeden varsayılanlara dön ve dosyayı onar
                var fallback = new AppSettings();
                TrySaveQuietly(fallback);
                return fallback;
            }
        }

        /// <summary>Verilen ayarları girintili UTF-8 JSON olarak settings.json dosyasına yazar.</summary>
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
                // Salt okunur klasör gibi durumlarda uygulamanın açılışını engelleme
            }
        }
    }
}
