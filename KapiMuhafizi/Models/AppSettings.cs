using System;
using System.Runtime.Serialization;
using KapiMuhafizi.Game;

namespace KapiMuhafizi.Models
{
    /// <summary>Oyun zorluğu. Zombi hızını çarpan olarak etkiler.</summary>
    public enum Difficulty
    {
        Easy,   // Kolay: 0,8x
        Normal  // Normal: 1,0x
    }

    /// <summary>
    /// settings.json dosyasında saklanan ayarlar.
    /// DataContractJsonSerializer ile okunur/yazılır.
    /// </summary>
    [DataContract]
    public class AppSettings
    {
        [DataMember(Order = 1)]
        public bool SoundOn { get; set; }

        // Enum değerleri dosyada okunabilir metin olarak ("Sword", "Bow") tutulur.
        [IgnoreDataMember]
        public WeaponType StartWeapon { get; set; }

        [IgnoreDataMember]
        public Difficulty Difficulty { get; set; }

        [DataMember(Order = 4)]
        public string LastUsername { get; set; }

        [DataMember(Name = "StartWeapon", Order = 2)]
        private string StartWeaponText
        {
            get { return StartWeapon.ToString(); }
            set
            {
                WeaponType weapon;
                StartWeapon = Enum.TryParse(value, true, out weapon) && Enum.IsDefined(typeof(WeaponType), weapon)
                    ? weapon : WeaponType.Sword;
            }
        }

        [DataMember(Name = "Difficulty", Order = 3)]
        private string DifficultyText
        {
            get { return Difficulty.ToString(); }
            set
            {
                Difficulty difficulty;
                Difficulty = Enum.TryParse(value, true, out difficulty) && Enum.IsDefined(typeof(Difficulty), difficulty)
                    ? difficulty : Difficulty.Normal;
            }
        }

        public AppSettings()
        {
            SetDefaults();
        }

        // Serileştirici kurucuyu çağırmaz; dosyada eksik alan varsa varsayılan değer kalsın diye
        // okuma başlamadan önce varsayılanlar atanır.
        [OnDeserializing]
        private void OnDeserializing(StreamingContext context)
        {
            SetDefaults();
        }

        private void SetDefaults()
        {
            SoundOn = true;
            StartWeapon = WeaponType.Sword;
            Difficulty = Difficulty.Normal;
            LastUsername = "";
        }

        /// <summary>Ayar formunda düzenlemek için kopya oluşturur.</summary>
        public AppSettings Clone()
        {
            return (AppSettings)MemberwiseClone();
        }
    }
}
