using System;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Game
{
    // Seviye ve oyun dengesi sabitleri
    public class LevelConfig
    {
        public const int ArenaWidth = 800;
        public const int ArenaHeight = 600;

        public const int NormalZombieHp = 3;
        public const float NormalZombieSpeed = 45f;
        public const int NormalKillScore = 10;
        public const int NormalPassPenalty = 10;
        public const int NormalGateDamage = 10;

        public const int FastZombieHp = 2;
        public const float FastZombieSpeed = 70f;
        public const int FastKillScore = 20;
        public const int FastPassPenalty = 20;
        public const int FastGateDamage = 15;

        public const int DefaultGateHp = 100;
        public const int MaxLevel = 3;
        public const float LevelTransitionDurationSec = 2.0f;

        public const int SwordDamage = 2;
        public const float SwordCooldownSec = 0.4f;
        public const float SwordEffectDurationSec = 0.16f;
        public const float SwordRangeOffset = 34f;
        public const int SwordBoxSize = 58;

        public const int BowDamage = 1;
        public const float BowCooldownSec = 0.6f;
        public const float ArrowSpeed = 460f;

        public int LevelNumber { get; private set; }
        public string Name { get; private set; }
        public int TotalZombies { get; private set; }
        public int FastZombieCount { get; private set; }
        public float SpeedMultiplier { get; private set; }
        public int SpawnIntervalMs { get; private set; }
        public int GateHp { get; private set; }

        public LevelConfig(int levelNumber, string name, int totalZombies, int fastZombieCount,
            float speedMultiplier, int spawnIntervalMs, int gateHp)
        {
            LevelNumber = levelNumber;
            Name = name;
            TotalZombies = totalZombies;
            FastZombieCount = fastZombieCount;
            SpeedMultiplier = speedMultiplier;
            SpawnIntervalMs = spawnIntervalMs;
            GateHp = gateHp;
        }

        public static LevelConfig GetLevel(int levelNumber)
        {
            switch (levelNumber)
            {
                case 1:
                    return new LevelConfig(1, "Köy Girişi", 15, 0, 1.0f, 1800, DefaultGateHp);
                case 2:
                    return new LevelConfig(2, "Orman Yolu", 25, 5, 1.3f, 1400, DefaultGateHp);
                case 3:
                    return new LevelConfig(3, "Kale Kapısı", 35, 12, 1.6f, 1000, DefaultGateHp);
                default:
                    throw new ArgumentOutOfRangeException("levelNumber", "Geçersiz seviye numarası.");
            }
        }

        public static float GetDifficultyMultiplier(Difficulty difficulty)
        {
            return difficulty == Difficulty.Easy ? 0.8f : 1.0f;
        }
    }
}
