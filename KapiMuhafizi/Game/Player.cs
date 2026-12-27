using System;
using System.Drawing;

namespace KapiMuhafizi.Game
{
    public class Player
    {
        public const int Size = 32;
        public const float MoveSpeed = 210f;

        public float X { get; private set; }
        public float Y { get; private set; }
        public float AimAngle { get; private set; }
        public WeaponType SelectedWeapon { get; set; }

        public Rectangle Bounds
        {
            get
            {
                return new Rectangle(
                    (int)Math.Round(X - Size / 2f),
                    (int)Math.Round(Y - Size / 2f),
                    Size,
                    Size);
            }
        }

        public Player(WeaponType startWeapon)
        {
            SelectedWeapon = startWeapon;
            ResetPosition();
        }

        public void ResetPosition()
        {
            X = LevelConfig.ArenaWidth / 2f;
            Y = Gate.WallY - 64f;
            AimAngle = -(float)(Math.PI / 2.0);
        }

        public void Update(float dt, bool moveUp, bool moveDown, bool moveLeft, bool moveRight)
        {
            float dx = 0f;
            float dy = 0f;

            if (moveLeft) dx -= 1f;
            if (moveRight) dx += 1f;
            if (moveUp) dy -= 1f;
            if (moveDown) dy += 1f;

            float length = (float)Math.Sqrt(dx * dx + dy * dy);
            if (length > 0f)
            {
                dx /= length;
                dy /= length;

                X += dx * MoveSpeed * dt;
                Y += dy * MoveSpeed * dt;
            }

            // Muhafız sadece alt yarıda ve surların önünde hareket edebilir
            float half = Size / 2f;
            float minX = half;
            float maxX = LevelConfig.ArenaWidth - half;
            float minY = (LevelConfig.ArenaHeight / 2f) + half;
            float maxY = Gate.WallY - half - 2f;

            if (X < minX) X = minX;
            if (X > maxX) X = maxX;
            if (Y < minY) Y = minY;
            if (Y > maxY) Y = maxY;
        }

        public void AimAt(float mouseX, float mouseY)
        {
            float dx = mouseX - X;
            float dy = mouseY - Y;
            if (Math.Abs(dx) > 0.001f || Math.Abs(dy) > 0.001f)
            {
                AimAngle = (float)Math.Atan2(dy, dx);
            }
        }
    }
}
