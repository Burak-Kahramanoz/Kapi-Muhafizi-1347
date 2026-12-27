using System;
using System.Drawing;

namespace KapiMuhafizi.Game
{
    public enum ZombieType
    {
        Normal,
        Fast
    }

    public class Zombie
    {
        public const int DefaultSize = 28;

        public ZombieType Type { get; private set; }
        public float X { get; private set; }
        public float Y { get; private set; }
        public float TargetX { get; private set; }
        public float TargetY { get; private set; }
        public float Speed { get; private set; }
        public int MaxHp { get; private set; }
        public int Hp { get; private set; }
        public int KillScore { get; private set; }
        public int PassPenalty { get; private set; }
        public int GateDamage { get; private set; }

        public bool IsAlive
        {
            get { return Hp > 0; }
        }

        public Rectangle Bounds
        {
            get
            {
                return new Rectangle(
                    (int)Math.Round(X - DefaultSize / 2f),
                    (int)Math.Round(Y - DefaultSize / 2f),
                    DefaultSize,
                    DefaultSize);
            }
        }

        public float RemainingDistance
        {
            get
            {
                float dx = TargetX - X;
                float dy = TargetY - Y;
                return (float)Math.Sqrt(dx * dx + dy * dy);
            }
        }

        public Zombie(ZombieType type, float startX, float startY, PointF target,
            float speedMultiplier, float difficultyMultiplier)
        {
            Type = type;
            X = startX;
            Y = startY;
            TargetX = target.X;
            TargetY = target.Y;

            if (type == ZombieType.Fast)
            {
                MaxHp = LevelConfig.FastZombieHp;
                Speed = LevelConfig.FastZombieSpeed * speedMultiplier * difficultyMultiplier;
                KillScore = LevelConfig.FastKillScore;
                PassPenalty = LevelConfig.FastPassPenalty;
                GateDamage = LevelConfig.FastGateDamage;
            }
            else
            {
                MaxHp = LevelConfig.NormalZombieHp;
                Speed = LevelConfig.NormalZombieSpeed * speedMultiplier * difficultyMultiplier;
                KillScore = LevelConfig.NormalKillScore;
                PassPenalty = LevelConfig.NormalPassPenalty;
                GateDamage = LevelConfig.NormalGateDamage;
            }

            Hp = MaxHp;
        }

        // Çapraz yürüyüşte hız değişmesin diye yön vektörünü normalize ederek ilerletir
        public void Update(float dt)
        {
            float dx = TargetX - X;
            float dy = TargetY - Y;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distance <= 0f)
            {
                return;
            }

            float step = Math.Min(Speed * dt, distance);
            X += (dx / distance) * step;
            Y += (dy / distance) * step;
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0)
            {
                return;
            }
            Hp = Math.Max(0, Hp - damage);
        }
    }
}
