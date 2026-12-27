using System;
using System.Drawing;

namespace KapiMuhafizi.Game
{
    public class Gate
    {
        public const int WallHeight = 52;
        public const int WallY = LevelConfig.ArenaHeight - WallHeight;
        public const int OpeningWidth = 140;
        public const int OpeningX = (LevelConfig.ArenaWidth - OpeningWidth) / 2;

        public int MaxHp { get; private set; }
        public int Hp { get; private set; }

        public bool IsDestroyed
        {
            get { return Hp <= 0; }
        }

        public Rectangle LeftWallBounds
        {
            get { return new Rectangle(0, WallY, OpeningX, WallHeight); }
        }

        public Rectangle RightWallBounds
        {
            get
            {
                int rightX = OpeningX + OpeningWidth;
                return new Rectangle(rightX, WallY, LevelConfig.ArenaWidth - rightX, WallHeight);
            }
        }

        // Zombi bu alana değdiğinde kapıdan geçmiş sayılır
        public Rectangle OpeningBounds
        {
            get { return new Rectangle(OpeningX, WallY, OpeningWidth, WallHeight); }
        }

        public Gate(int maxHp)
        {
            Reset(maxHp);
        }

        public void Reset(int maxHp)
        {
            MaxHp = maxHp;
            Hp = maxHp;
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0)
            {
                return;
            }
            Hp = Math.Max(0, Hp - damage);
        }

        // Zombilerin yürüyeceği kapı içi hedef noktası
        public PointF PickTargetPoint(Random rng)
        {
            int margin = 20;
            int minX = OpeningX + margin;
            int maxX = OpeningX + OpeningWidth - margin;
            float targetX = rng.Next(minX, maxX + 1);
            float targetY = WallY + (WallHeight / 2f);
            return new PointF(targetX, targetY);
        }
    }
}
