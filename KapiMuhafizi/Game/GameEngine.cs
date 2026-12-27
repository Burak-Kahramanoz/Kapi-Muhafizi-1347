using System;
using System.Collections.Generic;
using System.Drawing;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Game
{
    // Oyun akışını, seviyeleri ve çarpışmaları yöneten sınıf
    public class GameEngine
    {
        private readonly User user;
        private readonly AppSettings settings;
        private readonly Random rng;
        private readonly List<ZombieType> spawnQueue = new List<ZombieType>();

        private float spawnTimerSec;
        private int spawnedInLevel;
        private float attackCooldownSec;
        private float swordEffectTimerSec;
        private float levelTransitionTimerSec;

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
        public int LastLevelBonus { get; private set; }

        public bool IsPaused { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool HasWon { get; private set; }

        public bool IsInLevelTransition
        {
            get { return levelTransitionTimerSec > 0f && !IsGameOver; }
        }

        public bool IsSwordEffectActive
        {
            get { return swordEffectTimerSec > 0f; }
        }
        public Rectangle LastSwordHitBox { get; private set; }
        public float LastSwordAngle { get; private set; }

        public bool MoveUp { get; set; }
        public bool MoveDown { get; set; }
        public bool MoveLeft { get; set; }
        public bool MoveRight { get; set; }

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

        public void Start()
        {
            Score = 0;
            Level1Kills = 0;
            Level2Kills = 0;
            Level3Kills = 0;
            ZombiesPassed = 0;
            LastLevelBonus = 0;
            IsPaused = false;
            IsGameOver = false;
            HasWon = false;
            attackCooldownSec = 0f;
            swordEffectTimerSec = 0f;
            levelTransitionTimerSec = 0f;

            Player.ResetPosition();
            StartLevel(1, false);
            ScoreChanged?.Invoke(Score);
        }

        private void StartLevel(int levelNumber, bool showTransitionBanner)
        {
            CurrentLevel = LevelConfig.GetLevel(levelNumber);
            Zombies.Clear();
            Arrows.Clear();
            BuildSpawnQueue(CurrentLevel);
            spawnedInLevel = 0;
            spawnTimerSec = 0.4f;
            swordEffectTimerSec = 0f;
            levelTransitionTimerSec = showTransitionBanner ? LevelConfig.LevelTransitionDurationSec : 0f;

            Gate.Reset(CurrentLevel.GateHp);
            LevelChanged?.Invoke(CurrentLevel.LevelNumber);
            GateHealthChanged?.Invoke(Gate.Hp);
        }

        // Seviyedeki normal ve hızlı zombi sayılarını hazırlayıp sırayı karıştırır
        private void BuildSpawnQueue(LevelConfig config)
        {
            spawnQueue.Clear();
            int fastCount = Math.Max(0, Math.Min(config.FastZombieCount, config.TotalZombies));
            int normalCount = config.TotalZombies - fastCount;

            for (int i = 0; i < normalCount; i++)
            {
                spawnQueue.Add(ZombieType.Normal);
            }
            for (int i = 0; i < fastCount; i++)
            {
                spawnQueue.Add(ZombieType.Fast);
            }

            for (int i = spawnQueue.Count - 1; i > 0; i--)
            {
                int swapIndex = rng.Next(i + 1);
                ZombieType temp = spawnQueue[i];
                spawnQueue[i] = spawnQueue[swapIndex];
                spawnQueue[swapIndex] = temp;
            }
        }

        public void SetPaused(bool paused)
        {
            if (IsGameOver)
            {
                return;
            }
            IsPaused = paused;
            if (paused)
            {
                MoveUp = false;
                MoveDown = false;
                MoveLeft = false;
                MoveRight = false;
            }
        }

        public void SkipLevelTransition()
        {
            if (IsInLevelTransition)
            {
                levelTransitionTimerSec = 0f;
            }
        }

        public void UpdateAim(float mouseX, float mouseY)
        {
            if (IsGameOver || IsPaused)
            {
                return;
            }
            Player.AimAt(mouseX, mouseY);
        }

        public void SelectWeapon(WeaponType weapon)
        {
            if (IsGameOver || IsPaused)
            {
                return;
            }
            Player.SelectedWeapon = weapon;
        }

        public bool TryAttack()
        {
            if (IsGameOver || IsPaused || IsInLevelTransition || attackCooldownSec > 0f)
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

            // Vuruş alanındaki tüm zombilere hasar ver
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

        public void Update(float dt)
        {
            if (IsGameOver || IsPaused || dt <= 0f)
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

            if (levelTransitionTimerSec > 0f)
            {
                levelTransitionTimerSec = Math.Max(0f, levelTransitionTimerSec - dt);
                Player.Update(dt, MoveUp, MoveDown, MoveLeft, MoveRight);
                return;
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
                        break; // İlk çarptığı zombiye vurup kaybolur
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
            if (IsGameOver || CurrentLevel == null || IsInLevelTransition)
            {
                return;
            }

            if (spawnedInLevel >= CurrentLevel.TotalZombies && Zombies.Count == 0)
            {
                // Seviye sonunda kapı canı sıfırlanmadan önce kalan can x 2 bonusu eklenir
                LastLevelBonus = Gate.Hp * 2;
                SetScore(Score + LastLevelBonus);

                if (CurrentLevel.LevelNumber < LevelConfig.MaxLevel)
                {
                    StartLevel(CurrentLevel.LevelNumber + 1, true);
                }
                else
                {
                    EndGame(true);
                }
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
            ZombieType type = spawnedInLevel < spawnQueue.Count
                ? spawnQueue[spawnedInLevel]
                : ZombieType.Normal;

            var zombie = new Zombie(
                type,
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

                if (zombie.RemainingDistance <= 0f || zombie.Bounds.IntersectsWith(opening))
                {
                    Zombies.RemoveAt(i);
                    ZombiesPassed++;

                    SetScore(Math.Max(0, Score - zombie.PassPenalty));
                    Gate.TakeDamage(zombie.GateDamage);
                    GateHealthChanged?.Invoke(Gate.Hp);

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
                return;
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
