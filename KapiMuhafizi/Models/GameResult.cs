using System;

namespace KapiMuhafizi.Models
{
    /// <summary>
    /// Bir oyunun sonucu. GameForm oyunu bitirince bu nesneyi Result özelliğiyle döndürür,
    /// MainMenuForm da ScoreRepository.Save ile veritabanına yazar.
    /// </summary>
    public class GameResult
    {
        public int Id { get; set; }              // Veritabanından okunurken dolar
        public int UserId { get; set; }
        public string Username { get; set; }     // Genel skor tablosunda gösterilir
        public int Score { get; set; }
        public int Level { get; set; }           // Ulaşılan son seviye (1, 2 veya 3)
        public int Level1Kills { get; set; }
        public int Level2Kills { get; set; }
        public int Level3Kills { get; set; }
        public int ZombiesPassed { get; set; }   // Kapıdan içeri geçen zombi sayısı
        public int GateHpLeft { get; set; }
        public bool Won { get; set; }
        public DateTime PlayedAt { get; set; }   // UTC

        /// <summary>Toplam öldürülen zombi: seviye sayaçlarının toplamı.</summary>
        public int ZombiesKilled
        {
            get { return Level1Kills + Level2Kills + Level3Kills; }
        }
    }
}
