using System;
using System.Drawing;

namespace KapiMuhafizi.Game
{
    /// <summary>
    /// Ekranın alt kenarındaki kale duvarı ve ortasındaki kapı açıklığını temsil eder.
    /// </summary>
    public class Gate
    {
        public const int WallHeight = 52;
        public const int WallY = LevelConfig.ArenaHeight - WallHeight; // 548
        public const int OpeningWidth = 140;
        public const int OpeningX = (LevelConfig.ArenaWidth - OpeningWidth) / 2; // 330

        public int MaxHp { get; private set; }
        public int Hp { get; private set; }

        public bool IsDestroyed
        {
            get { return Hp <= 0; }
        }

        /// <summary>Sol sur duvarı alanı.</summary>
        public Rectangle LeftWallBounds
        {
            get { return new Rectangle(0, WallY, OpeningX, WallHeight); }
        }

        /// <summary>Sağ sur duvarı alanı.</summary>
        public Rectangle RightWallBounds
        {
            get
            {
                int rightX = OpeningX + OpeningWidth;
                return new Rectangle(rightX, WallY, LevelConfig.ArenaWidth - rightX, WallHeight);
            }
        }

        /// <summary>Kapı açıklığının çarpışma kutusu. Zombi buraya değerse içeri geçmiş sayılır.</summary>
        public Rectangle OpeningBounds
        {
            get { return new Rectangle(OpeningX, WallY, OpeningWidth, WallHeight); }
        }

        public Gate(int maxHp)
        {
            Reset(maxHp);
        }

        /// <summary>Kapı canını verilen değere sıfırlar.</summary>
        public void Reset(int maxHp)
        {
            MaxHp = maxHp;
            Hp = maxHp;
        }

        /// <summary>Kapıya hasar uygular; can 0'ın altına düşmez.</summary>
        public void TakeDamage(int damage)
        {
            if (damage <= 0)
            {
                return;
            }
            Hp = Math.Max(0, Hp - damage);
        }

        /// <summary>Kapı giriş alanı içinden rastgele sabit bir hedef noktası seçer.</summary>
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
