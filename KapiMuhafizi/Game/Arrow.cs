using System;
using System.Drawing;

namespace KapiMuhafizi.Game
{
    public class Arrow
    {
        public const int HitBoxSize = 10;

        public float X { get; private set; }
        public float Y { get; private set; }
        public float Angle { get; private set; }
        public float VelocityX { get; private set; }
        public float VelocityY { get; private set; }
        public int Damage { get; private set; }

        public Rectangle Bounds
        {
            get
            {
                return new Rectangle(
                    (int)Math.Round(X - HitBoxSize / 2f),
                    (int)Math.Round(Y - HitBoxSize / 2f),
                    HitBoxSize,
                    HitBoxSize);
            }
        }

        public Arrow(float startX, float startY, float angle, float speed, int damage)
        {
            X = startX;
            Y = startY;
            Angle = angle;
            VelocityX = (float)Math.Cos(angle) * speed;
            VelocityY = (float)Math.Sin(angle) * speed;
            Damage = damage;
        }

        public void Update(float dt)
        {
            X += VelocityX * dt;
            Y += VelocityY * dt;
        }

        public bool IsOutOfBounds(int arenaWidth, int arenaHeight)
        {
            const float margin = 24f;
            return X < -margin || X > arenaWidth + margin || Y < -margin || Y > arenaHeight + margin;
        }
    }
}
