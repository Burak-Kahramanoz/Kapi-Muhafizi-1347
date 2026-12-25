using System;
using System.Collections.Generic;
using System.Drawing;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Game
{
    /// <summary>
    /// Oyun durumunu ve güncelleme döngüsünü yöneten çekirdek motor.
    /// Form katmanına olaylar (event) aracılığıyla bildirim gönderir.
    /// </summary>
    public class GameEngine
    {
        private readonly User user;
        private readonly AppSettings settings;
        private readonly Random rng;

        private float spawnTimerSec;
        private int spawnedInLevel;

        // Bölüm 5'te tanımlanan zorunlu olaylar
        public event Action<int> ScoreChanged;
        public event Action<int> LevelChanged;
        public event Action<int> GateHealthChanged;
        public event Action<GameResult> GameEnded;

        public Player Player { get; private set; }
        public Gate Gate { get; private set; }
        public List<Zombie> Zombies { get; private set; }
        public LevelConfig CurrentLevel { get; private set; }

        public int Score { get; private set; }
        public int Level1Kills { get; private set; }
        public int Level2Kills { get; private set; }
        public int Level3Kills { get; private set; }
        public int ZombiesPassed { get; private set; }

        public bool IsGameOver { get; private set; }
        public bool HasWon { get; private set; }

        // Klavyeden gelen anlık hareket tuş durumları
        public bool MoveUp { get; set; }
        public bool MoveDown { get; set; }
        public bool MoveLeft { get; set; }
        public bool MoveRight { get; set; }

        /// <summary>Mevcut seviyede doğacak + sahnede yürüyen toplam kalan zombi sayısı.</summary>
        public int RemainingZombiesInLevel
        {
            get
            {
                if (CurrentLevel == null)
                {
                    return 0;
                }
                int waitingToSpawn = Math.Max(0, CurrentLevel.TotalZombies - spawnedInLevel);
                return waitingToSpawn + Zombies.Count;
            }
        }

        public GameEngine(User user, AppSettings settings, Random random = null)
        {
            this.user = user ?? new User { Id = 0, Username = "Muhafız" };
            this.settings = settings ?? new AppSettings();
            rng = random ?? new Random();

            Player = new Player(this.settings.StartWeapon);
            Gate = new Gate(LevelConfig.DefaultGateHp);
            Zombies = new List<Zombie>();
        }

        /// <summary>Oyunu 1. seviyeden başlatır ve başlangıç olaylarını tetikler.</summary>
        public void Start()
        {
            Score = 0;
            Level1Kills = 0;
            Level2Kills = 0;
            Level3Kills = 0;
            ZombiesPassed = 0;
            IsGameOver = false;
            HasWon = false;

            StartLevel(1);
            ScoreChanged?.Invoke(Score);
        }

        private void StartLevel(int levelNumber)
        {
            CurrentLevel = LevelConfig.GetLevel(levelNumber);
            Zombies.Clear();
            spawnedInLevel = 0;
            // İlk zombi kısa süre sonra doğsun, sonrakiler seviye aralığıyla gelsin
            spawnTimerSec = 0.4f;

            Gate.Reset(CurrentLevel.GateHp);
            LevelChanged?.Invoke(CurrentLevel.LevelNumber);
            GateHealthChanged?.Invoke(Gate.Hp);
        }

        /// <summary>Fare hareket ettikçe nişan yönünü günceller.</summary>
        public void UpdateAim(float mouseX, float mouseY)
        {
            if (IsGameOver)
            {
                return;
            }
            Player.AimAt(mouseX, mouseY);
        }

        /// <summary>Delta-time (saniye) ile oyun dünyasını bir adım ilerletir.</summary>
        public void Update(float dt)
        {
            if (IsGameOver || dt <= 0f)
            {
                return;
            }

            // Pencere taşınması gibi büyük gecikmelerde sıçramayı sınırla
            if (dt > 0.1f)
            {
                dt = 0.1f;
            }

            Player.Update(dt, MoveUp, MoveDown, MoveLeft, MoveRight);
            UpdateSpawning(dt);
            UpdateZombies(dt);

            if (IsGameOver)
            {
                return;
            }

            // Seviyedeki tüm zombiler doğdu ve sahnede zombi kalmadıysa seviye tamamlandı
            if (spawnedInLevel >= CurrentLevel.TotalZombies && Zombies.Count == 0)
            {
                // Başarıyla biten seviyede kalan kapı canı x 2 bonusu
                SetScore(Score + (Gate.Hp * 2));
                EndGame(true);
            }
        }

        private void UpdateSpawning(float dt)
        {
            if (spawnedInLevel >= CurrentLevel.TotalZombies)
            {
                return;
            }

            spawnTimerSec -= dt;
            if (spawnTimerSec <= 0f)
            {
                SpawnNextZombie();
                spawnTimerSec = CurrentLevel.SpawnIntervalMs / 1000f;
            }
        }

        private void SpawnNextZombie()
        {
            int half = Zombie.DefaultSize / 2;
            float spawnX = rng.Next(half, LevelConfig.ArenaWidth - half + 1);
            float spawnY = 0f;
            PointF target = Gate.PickTargetPoint(rng);
            float diffMultiplier = LevelConfig.GetDifficultyMultiplier(settings.Difficulty);

            var zombie = new Zombie(
                ZombieType.Normal,
                spawnX,
                spawnY,
                target,
                CurrentLevel.SpeedMultiplier,
                diffMultiplier);

            Zombies.Add(zombie);
            spawnedInLevel++;
        }

        private void UpdateZombies(float dt)
        {
            Rectangle opening = Gate.OpeningBounds;

            for (int i = Zombies.Count - 1; i >= 0; i--)
            {
                Zombie zombie = Zombies[i];
                zombie.Update(dt);

                // Zombi hedefine ulaştıysa veya kapı açıklığıyla kesiştiyse içeri geçmiş sayılır
                if (zombie.RemainingDistance <= 0f || zombie.Bounds.IntersectsWith(opening))
                {
                    Zombies.RemoveAt(i);
                    ZombiesPassed++;

                    SetScore(Math.Max(0, Score - zombie.PassPenalty));
                    Gate.TakeDamage(zombie.GateDamage);
                    GateHealthChanged?.Invoke(Gate.Hp);

                    // Son zombi kapıyı yıkarsa önce yenilgiyi işle ve bonus verme
                    if (Gate.IsDestroyed)
                    {
                        EndGame(false);
                        return;
                    }
                }
            }
        }

        protected void SetScore(int newScore)
        {
            int clamped = Math.Max(0, newScore);
            if (clamped != Score)
            {
                Score = clamped;
                ScoreChanged?.Invoke(Score);
            }
        }

        private void EndGame(bool won)
        {
            if (IsGameOver)
            {
                return; // GameEnded yalnızca bir kez tetiklenir
            }

            IsGameOver = true;
            HasWon = won;

            var result = new GameResult
            {
                UserId = user.Id,
                Username = user.Username,
                Score = Score,
                Level = CurrentLevel.LevelNumber,
                Level1Kills = Level1Kills,
                Level2Kills = Level2Kills,
                Level3Kills = Level3Kills,
                ZombiesPassed = ZombiesPassed,
                GateHpLeft = Math.Max(0, Gate.Hp),
                Won = won,
                PlayedAt = DateTime.UtcNow
            };

            GameEnded?.Invoke(result);
        }
    }
}
