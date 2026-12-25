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
        private float attackCooldownSec;
        private float swordEffectTimerSec;

        // Bölüm 5'te tanımlanan zorunlu olaylar
        public event Action<int> ScoreChanged;
        public event Action<int> LevelChanged;
        public event Action<int> GateHealthChanged;
        public event Action<GameResult> GameEnded;

        public Player Player { get; private set; }
        public Gate Gate { get; private set; }
        public List<Zombie> Zombies { get; private set; }
        public List<Arrow> Arrows { get; private set; }
        public LevelConfig CurrentLevel { get; private set; }

        public int Score { get; private set; }
        public int Level1Kills { get; private set; }
        public int Level2Kills { get; private set; }
        public int Level3Kills { get; private set; }
        public int ZombiesPassed { get; private set; }

        public bool IsGameOver { get; private set; }
        public bool HasWon { get; private set; }

        // Kılıç savurma görsel efekti için son vuruş alanı ve açı bilgisi
        public bool IsSwordEffectActive
        {
            get { return swordEffectTimerSec > 0f; }
        }
        public Rectangle LastSwordHitBox { get; private set; }
        public float LastSwordAngle { get; private set; }
        public float AttackCooldownRemaining
        {
            get { return attackCooldownSec; }
        }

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
            Arrows = new List<Arrow>();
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
            attackCooldownSec = 0f;
            swordEffectTimerSec = 0f;

            StartLevel(1);
            ScoreChanged?.Invoke(Score);
        }

        private void StartLevel(int levelNumber)
        {
            CurrentLevel = LevelConfig.GetLevel(levelNumber);
            Zombies.Clear();
            Arrows.Clear();
            spawnedInLevel = 0;
            spawnTimerSec = 0.4f;
            swordEffectTimerSec = 0f;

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

        /// <summary>Aktif silahı değiştirir (1: Kılıç, 2: Ok).</summary>
        public void SelectWeapon(WeaponType weapon)
        {
            if (IsGameOver)
            {
                return;
            }
            Player.SelectedWeapon = weapon;
        }

        /// <summary>
        /// Seçili silahla saldırı dener. Bekleme süresi (cooldown) dolmadıysa false döner.
        /// </summary>
        public bool TryAttack()
        {
            if (IsGameOver || attackCooldownSec > 0f)
            {
                return false;
            }

            if (Player.SelectedWeapon == WeaponType.Sword)
            {
                PerformSwordAttack();
                attackCooldownSec = LevelConfig.SwordCooldownSec;
            }
            else
            {
                FireArrow();
                attackCooldownSec = LevelConfig.BowCooldownSec;
            }

            return true;
        }

        private void PerformSwordAttack()
        {
            float angle = Player.AimAngle;
            float centerX = Player.X + (float)Math.Cos(angle) * LevelConfig.SwordRangeOffset;
            float centerY = Player.Y + (float)Math.Sin(angle) * LevelConfig.SwordRangeOffset;
            int boxSize = LevelConfig.SwordBoxSize;

            var hitBox = new Rectangle(
                (int)Math.Round(centerX - boxSize / 2f),
                (int)Math.Round(centerY - boxSize / 2f),
                boxSize,
                boxSize);

            LastSwordHitBox = hitBox;
            LastSwordAngle = angle;
            swordEffectTimerSec = LevelConfig.SwordEffectDurationSec;

            // Alandaki tüm zombilere kılıç hasarı uygula
            for (int i = Zombies.Count - 1; i >= 0; i--)
            {
                if (Zombies[i].Bounds.IntersectsWith(hitBox))
                {
                    DamageZombieAt(i, LevelConfig.SwordDamage);
                }
            }

            CheckLevelCompletion();
        }

        private void FireArrow()
        {
            float angle = Player.AimAngle;
            float spawnOffset = (Player.Size / 2f) + 4f;
            float startX = Player.X + (float)Math.Cos(angle) * spawnOffset;
            float startY = Player.Y + (float)Math.Sin(angle) * spawnOffset;

            var arrow = new Arrow(startX, startY, angle, LevelConfig.ArrowSpeed, LevelConfig.BowDamage);
            Arrows.Add(arrow);
        }

        /// <summary>Delta-time (saniye) ile oyun dünyasını bir adım ilerletir.</summary>
        public void Update(float dt)
        {
            if (IsGameOver || dt <= 0f)
            {
                return;
            }

            if (dt > 0.1f)
            {
                dt = 0.1f;
            }

            if (attackCooldownSec > 0f)
            {
                attackCooldownSec = Math.Max(0f, attackCooldownSec - dt);
            }

            if (swordEffectTimerSec > 0f)
            {
                swordEffectTimerSec = Math.Max(0f, swordEffectTimerSec - dt);
            }

            Player.Update(dt, MoveUp, MoveDown, MoveLeft, MoveRight);
            UpdateArrows(dt);
            UpdateSpawning(dt);
            UpdateZombies(dt);

            if (IsGameOver)
            {
                return;
            }

            CheckLevelCompletion();
        }

        private void UpdateArrows(float dt)
        {
            for (int i = Arrows.Count - 1; i >= 0; i--)
            {
                Arrow arrow = Arrows[i];
                arrow.Update(dt);

                if (arrow.IsOutOfBounds(LevelConfig.ArenaWidth, LevelConfig.ArenaHeight))
                {
                    Arrows.RemoveAt(i);
                    continue;
                }

                Rectangle arrowBounds = arrow.Bounds;
                for (int z = Zombies.Count - 1; z >= 0; z--)
                {
                    if (arrowBounds.IntersectsWith(Zombies[z].Bounds))
                    {
                        DamageZombieAt(z, arrow.Damage);
                        Arrows.RemoveAt(i);
                        break; // Ok yalnızca ilk çarptığı zombiyi vurur
                    }
                }
            }
        }

        private void DamageZombieAt(int index, int damage)
        {
            Zombie zombie = Zombies[index];
            zombie.TakeDamage(damage);

            if (!zombie.IsAlive)
            {
                Zombies.RemoveAt(index);
                IncrementCurrentLevelKills();
                SetScore(Score + zombie.KillScore);
            }
        }

        private void IncrementCurrentLevelKills()
        {
            if (CurrentLevel == null)
            {
                return;
            }

            switch (CurrentLevel.LevelNumber)
            {
                case 1:
                    Level1Kills++;
                    break;
                case 2:
                    Level2Kills++;
                    break;
                case 3:
                    Level3Kills++;
                    break;
            }
        }

        private void CheckLevelCompletion()
        {
            if (IsGameOver || CurrentLevel == null)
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

        private void SetScore(int newScore)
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
