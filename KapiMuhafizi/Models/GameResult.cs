using System;

namespace KapiMuhafizi.Models
{
    public class GameResult
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public int Score { get; set; }
        public int Level { get; set; }
        public int Level1Kills { get; set; }
        public int Level2Kills { get; set; }
        public int Level3Kills { get; set; }
        public int ZombiesPassed { get; set; }
        public int GateHpLeft { get; set; }
        public bool Won { get; set; }
        public DateTime PlayedAt { get; set; }

        public int ZombiesKilled
        {
            get { return Level1Kills + Level2Kills + Level3Kills; }
        }
    }
}
