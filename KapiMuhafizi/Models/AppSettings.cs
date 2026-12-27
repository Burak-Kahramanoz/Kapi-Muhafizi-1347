using System;
using System.Runtime.Serialization;
using KapiMuhafizi.Game;

namespace KapiMuhafizi.Models
{
    public enum Difficulty
    {
        Easy,
        Normal
    }

    [DataContract]
    public class AppSettings
    {
        [DataMember(Order = 1)]
        public bool SoundOn { get; set; }

        [IgnoreDataMember]
        public WeaponType StartWeapon { get; set; }

        [IgnoreDataMember]
        public Difficulty Difficulty { get; set; }

        [DataMember(Order = 4)]
        public string LastUsername { get; set; }

        // JSON içinde enum değerleri metin olarak ("Sword", "Bow") saklanır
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

        // JSON okunurken eksik alan olursa varsayılan değerler korunsun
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

        public AppSettings Clone()
        {
            return (AppSettings)MemberwiseClone();
        }
    }
}
