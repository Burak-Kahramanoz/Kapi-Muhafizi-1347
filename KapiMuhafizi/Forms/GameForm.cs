using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using KapiMuhafizi.Game;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Forms
{
    /// <summary>
    /// Oyunun oynandığı form (40 piksel üst HUD + 800x600 piksel sabit oyun alanı).
    /// Çizim yalnızca Paint olayında, zamanlama Stopwatch delta-time ile yapılır.
    /// </summary>
    public partial class GameForm : Form
    {
        private const int HudHeight = 40;

        private readonly User currentUser;
        private readonly AppSettings settings;
        private readonly Stopwatch stopwatch = new Stopwatch();

        private GameEngine engine;
        private int displayedGateHp = LevelConfig.DefaultGateHp;
        private int lastRemainingCount = -1;
        private bool isAttackMouseDown;

        /// <summary>Oyun tamamlanınca dolar; yarıda kalırsa null kalır.</summary>
        public GameResult Result { get; private set; }

        // Designer için parametresiz kurucu: oyun döngüsünü başlatmaz.
        public GameForm()
        {
            InitializeComponent();
        }

        public GameForm(User user, AppSettings settings) : this()
        {
            currentUser = user;
            this.settings = settings ?? new AppSettings();
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || currentUser == null)
            {
                return;
            }

            lblUser.Text = "Muhafız: " + currentUser.Username;
            engine = new GameEngine(currentUser, settings);

            // Oyun başlamadan önce motor olaylarına bir kez abone ol
            SubscribeEngineEvents();
            UpdateWeaponHud();

            engine.Start();
            UpdateRemainingHud();

            stopwatch.Restart();
            gameTimer.Start();
        }

        private void SubscribeEngineEvents()
        {
            if (engine == null)
            {
                return;
            }

            engine.ScoreChanged += UpdateScore;
            engine.LevelChanged += UpdateLevel;
            engine.GateHealthChanged += UpdateGateHealth;
            engine.GameEnded += OnGameEnded;
        }

        private void UnsubscribeEngineEvents()
        {
            if (engine == null)
            {
                return;
            }

            engine.ScoreChanged -= UpdateScore;
            engine.LevelChanged -= UpdateLevel;
            engine.GateHealthChanged -= UpdateGateHealth;
            engine.GameEnded -= OnGameEnded;
        }

        private void UpdateScore(int score)
        {
            lblScore.Text = "Puan: " + score;
        }

        private void UpdateLevel(int levelNumber)
        {
            string name = engine != null && engine.CurrentLevel != null
                ? engine.CurrentLevel.Name
                : "";
            lblLevel.Text = "Level " + levelNumber + ": " + name;
        }

        private void UpdateGateHealth(int gateHp)
        {
            displayedGateHp = Math.Max(0, gateHp);
            int maxHp = engine != null ? engine.Gate.MaxHp : LevelConfig.DefaultGateHp;
            lblGateHp.Text = displayedGateHp + "/" + maxHp;
            pnlGateBar.Invalidate();
        }

        private void UpdateWeaponHud()
        {
            if (engine == null)
            {
                return;
            }

            string weaponName = engine.Player.SelectedWeapon == WeaponType.Bow ? "Ok [2]" : "Kılıç [1]";
            lblWeapon.Text = "Silah: " + weaponName;
        }

        private void UpdateRemainingHud()
        {
            if (engine == null)
            {
                return;
            }

            int remaining = engine.RemainingZombiesInLevel;
            if (remaining != lastRemainingCount)
            {
                lastRemainingCount = remaining;
                lblRemaining.Text = "Kalan: " + remaining;
            }
        }

        private void OnGameEnded(GameResult result)
        {
            gameTimer.Stop();
            stopwatch.Stop();
            Result = result;
            UpdateRemainingHud();
            Invalidate();
        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (engine == null)
            {
                return;
            }

            float dt = (float)stopwatch.Elapsed.TotalSeconds;
            stopwatch.Restart();

            engine.Update(dt);
            if (isAttackMouseDown && Result == null)
            {
                engine.TryAttack();
            }
            UpdateRemainingHud();
            Invalidate();
        }

        // Yön tuşlarının form tarafından yakalanmasını sağlar
        protected override bool IsInputKey(Keys keyData)
        {
            Keys key = keyData & Keys.KeyCode;
            if (key == Keys.Up || key == Keys.Down || key == Keys.Left || key == Keys.Right)
            {
                return true;
            }
            return base.IsInputKey(keyData);
        }

        private void GameForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (engine == null)
            {
                return;
            }

            // Sonuç ekranı açıksa Enter veya Esc ile formu OK sonucuyla kapat
            if (Result != null && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space || e.KeyCode == Keys.Escape))
            {
                CloseWithResult();
                return;
            }

            // P veya Esc ile oyunu duraklat / devam ettir
            if (e.KeyCode == Keys.P || e.KeyCode == Keys.Escape)
            {
                TogglePause();
                return;
            }

            if (engine.IsPaused)
            {
                return;
            }

            // Ara ekrandayken Enter veya Space ile hemen seviyeye başla
            if (engine.IsInLevelTransition && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space))
            {
                engine.SkipLevelTransition();
                Invalidate();
                return;
            }

            // 1: Kılıç, 2: Ok silah seçimi
            if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1)
            {
                engine.SelectWeapon(WeaponType.Sword);
                UpdateWeaponHud();
                return;
            }
            if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2)
            {
                engine.SelectWeapon(WeaponType.Bow);
                UpdateWeaponHud();
                return;
            }

            SetMovementKey(e.KeyCode, true);
        }

        private void GameForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (engine == null)
            {
                return;
            }

            SetMovementKey(e.KeyCode, false);
        }

        private void SetMovementKey(Keys key, bool isPressed)
        {
            switch (key)
            {
                case Keys.W:
                case Keys.Up:
                    engine.MoveUp = isPressed;
                    break;
                case Keys.S:
                case Keys.Down:
                    engine.MoveDown = isPressed;
                    break;
                case Keys.A:
                case Keys.Left:
                    engine.MoveLeft = isPressed;
                    break;
                case Keys.D:
                case Keys.Right:
                    engine.MoveRight = isPressed;
                    break;
            }
        }

        private void GameForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (engine == null)
            {
                return;
            }
            engine.UpdateAim(e.X, e.Y - HudHeight);
        }

        private void pnlHud_MouseMove(object sender, MouseEventArgs e)
        {
            if (engine == null)
            {
                return;
            }
            engine.UpdateAim(e.X, e.Y - HudHeight);
        }

        private void GameForm_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }

            if (Result != null)
            {
                CloseWithResult();
                return;
            }

            if (engine != null)
            {
                if (engine.IsPaused)
                {
                    return;
                }
                if (engine.IsInLevelTransition)
                {
                    engine.SkipLevelTransition();
                    Invalidate();
                    return;
                }
                isAttackMouseDown = true;
                engine.UpdateAim(e.X, e.Y - HudHeight);
                engine.TryAttack();
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isAttackMouseDown = false;
            }
            base.OnMouseUp(e);
        }

        private void TogglePause()
        {
            if (engine == null || Result != null)
            {
                return;
            }

            if (!engine.IsPaused)
            {
                isAttackMouseDown = false;
                engine.SetPaused(true);
                gameTimer.Stop();
                stopwatch.Stop();
            }
            else
            {
                engine.SetPaused(false);
                // Devam edildiğinde zaman sayacını sıfırla ki konumlar sıçramasın
                stopwatch.Restart();
                gameTimer.Start();
            }

            Invalidate();
        }

        private void CloseWithResult()
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            gameTimer.Stop();
            stopwatch.Stop();
            UnsubscribeEngineEvents();

            // Oyun bittiyse sonuç ekranı pencereden kapatılsa da OK döndür; yarım kaldıysa Cancel döndür
            DialogResult = Result != null ? DialogResult.OK : DialogResult.Cancel;
        }

        private void pnlGateBar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int maxHp = engine != null ? engine.Gate.MaxHp : LevelConfig.DefaultGateHp;
            float ratio = maxHp > 0 ? (float)displayedGateHp / maxHp : 0f;
            if (ratio < 0f) ratio = 0f;
            if (ratio > 1f) ratio = 1f;

            int fillWidth = (int)Math.Round((pnlGateBar.Width - 2) * ratio);
            Color barColor = ratio > 0.5f
                ? Color.FromArgb(76, 175, 80)
                : (ratio > 0.25f ? Color.FromArgb(245, 176, 65) : Color.FromArgb(220, 68, 55));

            using (var fillBrush = new SolidBrush(barColor))
            using (var borderPen = new Pen(Color.FromArgb(140, 130, 120)))
            {
                if (fillWidth > 0)
                {
                    g.FillRectangle(fillBrush, 1, 1, fillWidth, pnlGateBar.Height - 2);
                }
                g.DrawRectangle(borderPen, 0, 0, pnlGateBar.Width - 1, pnlGateBar.Height - 1);
            }
        }

        private void GameForm_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            GraphicsState state = g.Save();
            g.TranslateTransform(0, HudHeight);
            g.SetClip(new Rectangle(0, 0, LevelConfig.ArenaWidth, LevelConfig.ArenaHeight));

            DrawArenaBackground(g);

            if (engine != null)
            {
                DrawGateAndWalls(g, engine.Gate);
                DrawZombies(g);
                DrawArrows(g);
                DrawSwordEffect(g);
                DrawPlayer(g, engine.Player);

                if (Result != null)
                {
                    DrawGameOverOverlay(g, Result);
                }
                else if (engine.IsPaused)
                {
                    DrawPauseOverlay(g);
                }
                else if (engine.IsInLevelTransition)
                {
                    DrawLevelTransitionOverlay(g, engine.CurrentLevel, engine.LastLevelBonus);
                }
            }

            g.Restore(state);
        }

        private static void DrawArenaBackground(Graphics g)
        {
            // Üst yarı ve muhafızın hareket edebildiği alt yarıyı hafif ton farkıyla ayır
            using (var topBrush = new SolidBrush(Color.FromArgb(50, 64, 42)))
            using (var bottomBrush = new SolidBrush(Color.FromArgb(58, 72, 48)))
            using (var pathBrush = new SolidBrush(Color.FromArgb(92, 82, 64)))
            using (var linePen = new Pen(Color.FromArgb(80, 96, 70), 1f))
            {
                int halfH = LevelConfig.ArenaHeight / 2;
                g.FillRectangle(topBrush, 0, 0, LevelConfig.ArenaWidth, halfH);
                g.FillRectangle(bottomBrush, 0, halfH, LevelConfig.ArenaWidth, halfH);

                // Kapıya giden toprak yol
                g.FillRectangle(pathBrush, Gate.OpeningX + 10, 0, Gate.OpeningWidth - 20, Gate.WallY);
                g.DrawLine(linePen, 0, halfH, LevelConfig.ArenaWidth, halfH);
            }
        }

        private static void DrawGateAndWalls(Graphics g, Gate gate)
        {
            using (var wallBrush = new SolidBrush(Color.FromArgb(105, 102, 98)))
            using (var wallBorder = new Pen(Color.FromArgb(58, 55, 52), 2f))
            using (var gateBrush = new SolidBrush(gate.IsDestroyed
                ? Color.FromArgb(55, 35, 25)
                : Color.FromArgb(132, 86, 46)))
            using (var gateBorder = new Pen(Color.FromArgb(72, 45, 22), 2f))
            {
                g.FillRectangle(wallBrush, gate.LeftWallBounds);
                g.DrawRectangle(wallBorder, gate.LeftWallBounds);

                g.FillRectangle(wallBrush, gate.RightWallBounds);
                g.DrawRectangle(wallBorder, gate.RightWallBounds);

                g.FillRectangle(gateBrush, gate.OpeningBounds);
                g.DrawRectangle(gateBorder, gate.OpeningBounds);
            }
        }

        private void DrawZombies(Graphics g)
        {
            using (var normalBrush = new SolidBrush(Color.FromArgb(88, 158, 72)))
            using (var fastBrush = new SolidBrush(Color.FromArgb(186, 58, 52)))
            using (var borderPen = new Pen(Color.FromArgb(30, 42, 26), 1.5f))
            using (var hpBackBrush = new SolidBrush(Color.FromArgb(45, 25, 25)))
            using (var hpFillBrush = new SolidBrush(Color.FromArgb(220, 72, 60)))
            {
                foreach (Zombie zombie in engine.Zombies)
                {
                    Rectangle bounds = zombie.Bounds;
                    Brush bodyBrush = zombie.Type == ZombieType.Fast ? fastBrush : normalBrush;
                    g.FillRectangle(bodyBrush, bounds);
                    g.DrawRectangle(borderPen, bounds);

                    // Zombi can çubuğu
                    int barW = bounds.Width;
                    int barY = bounds.Y - 6;
                    float hpRatio = zombie.MaxHp > 0 ? (float)zombie.Hp / zombie.MaxHp : 0f;
                    g.FillRectangle(hpBackBrush, bounds.X, barY, barW, 4);
                    g.FillRectangle(hpFillBrush, bounds.X, barY, (int)Math.Round(barW * hpRatio), 4);
                }
            }
        }

        private static void DrawPlayer(Graphics g, Player player)
        {
            Rectangle bounds = player.Bounds;
            using (var playerBrush = new SolidBrush(Color.FromArgb(68, 132, 208)))
            using (var borderPen = new Pen(Color.FromArgb(230, 236, 245), 2f))
            using (var aimPen = new Pen(Color.FromArgb(240, 200, 90), 2f))
            {
                g.FillRectangle(playerBrush, bounds);
                g.DrawRectangle(borderPen, bounds);

                // Nişan yönü çizgisi
                float tipX = player.X + (float)Math.Cos(player.AimAngle) * 26f;
                float tipY = player.Y + (float)Math.Sin(player.AimAngle) * 26f;
                g.DrawLine(aimPen, player.X, player.Y, tipX, tipY);
            }
        }

        private void DrawArrows(Graphics g)
        {
            using (var shaftPen = new Pen(Color.FromArgb(228, 198, 138), 2.5f))
            using (var tipBrush = new SolidBrush(Color.FromArgb(220, 226, 232)))
            {
                foreach (Arrow arrow in engine.Arrows)
                {
                    float dx = (float)Math.Cos(arrow.Angle);
                    float dy = (float)Math.Sin(arrow.Angle);
                    float tailX = arrow.X - dx * 9f;
                    float tailY = arrow.Y - dy * 9f;
                    float headX = arrow.X + dx * 6f;
                    float headY = arrow.Y + dy * 6f;

                    g.DrawLine(shaftPen, tailX, tailY, headX, headY);
                    g.FillRectangle(tipBrush, headX - 2f, headY - 2f, 4f, 4f);
                }
            }
        }

        private void DrawSwordEffect(Graphics g)
        {
            if (!engine.IsSwordEffectActive)
            {
                return;
            }

            Rectangle box = engine.LastSwordHitBox;
            float deg = (float)(engine.LastSwordAngle * 180.0 / Math.PI);

            using (var areaBrush = new SolidBrush(Color.FromArgb(65, 240, 230, 170)))
            using (var arcPen = new Pen(Color.FromArgb(230, 245, 245, 220), 3.5f))
            {
                g.FillRectangle(areaBrush, box);
                g.DrawArc(arcPen, box.X + 4, box.Y + 4, box.Width - 8, box.Height - 8, deg - 55f, 110f);
            }
        }

        private static void DrawGameOverOverlay(Graphics g, GameResult result)
        {
            using (var dimBrush = new SolidBrush(Color.FromArgb(185, 18, 15, 14)))
            using (var boxBrush = new SolidBrush(Color.FromArgb(46, 38, 34)))
            using (var borderPen = new Pen(Color.FromArgb(240, 200, 90), 2f))
            using (var titleFont = new Font("Consolas", 22F, FontStyle.Bold))
            using (var infoFont = new Font("Segoe UI", 11F, FontStyle.Regular))
            using (var hintFont = new Font("Segoe UI", 9.5F, FontStyle.Italic))
            using (var titleBrush = new SolidBrush(result.Won
                ? Color.FromArgb(110, 220, 120)
                : Color.FromArgb(235, 88, 75)))
            using (var textBrush = new SolidBrush(Color.White))
            using (var hintBrush = new SolidBrush(Color.Gainsboro))
            using (var centerFormat = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.FillRectangle(dimBrush, 0, 0, LevelConfig.ArenaWidth, LevelConfig.ArenaHeight);

                var box = new Rectangle(190, 175, 420, 240);
                g.FillRectangle(boxBrush, box);
                g.DrawRectangle(borderPen, box);

                string title = result.Won ? "Kale Kurtuldu!" : "Kapı Düştü!";
                string stats =
                    "Ulaşılan Seviye: " + result.Level + "\n" +
                    "Toplam Puan: " + result.Score + "\n" +
                    "Öldürülen Zombi: " + result.ZombiesKilled + "\n" +
                    "İçeri Geçen Zombi: " + result.ZombiesPassed + "\n" +
                    "Kalan Kapı Canı: " + result.GateHpLeft;

                g.DrawString(title, titleFont, titleBrush, LevelConfig.ArenaWidth / 2f, box.Y + 22, centerFormat);
                g.DrawString(stats, infoFont, textBrush, LevelConfig.ArenaWidth / 2f, box.Y + 72, centerFormat);
                g.DrawString("Ana menüye dönmek için tıklayın veya Enter tuşuna basın.",
                    hintFont, hintBrush, LevelConfig.ArenaWidth / 2f, box.Bottom - 34, centerFormat);
            }
        }

        private static void DrawLevelTransitionOverlay(Graphics g, LevelConfig level, int bonus)
        {
            using (var dimBrush = new SolidBrush(Color.FromArgb(145, 18, 15, 14)))
            using (var boxBrush = new SolidBrush(Color.FromArgb(46, 38, 34)))
            using (var borderPen = new Pen(Color.FromArgb(240, 200, 90), 2f))
            using (var titleFont = new Font("Consolas", 20F, FontStyle.Bold))
            using (var infoFont = new Font("Segoe UI", 11F, FontStyle.Regular))
            using (var titleBrush = new SolidBrush(Color.FromArgb(240, 200, 90)))
            using (var textBrush = new SolidBrush(Color.White))
            using (var centerFormat = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.FillRectangle(dimBrush, 0, 0, LevelConfig.ArenaWidth, LevelConfig.ArenaHeight);

                var box = new Rectangle(190, 205, 420, 175);
                g.FillRectangle(boxBrush, box);
                g.DrawRectangle(borderPen, box);

                string title = "Level " + level.LevelNumber + ": " + level.Name;
                string detail =
                    "Önceki Seviye Kapı Bonusu: +" + bonus + " puan\n" +
                    "Kapı Canı Yenilendi: 100 / 100\n" +
                    "Zombi Sayısı: " + level.TotalZombies + " (Hız: " + level.SpeedMultiplier.ToString("0.0") + "x)";

                g.DrawString(title, titleFont, titleBrush, LevelConfig.ArenaWidth / 2f, box.Y + 22, centerFormat);
                g.DrawString(detail, infoFont, textBrush, LevelConfig.ArenaWidth / 2f, box.Y + 72, centerFormat);
            }
        }

        private static void DrawPauseOverlay(Graphics g)
        {
            using (var dimBrush = new SolidBrush(Color.FromArgb(155, 18, 15, 14)))
            using (var boxBrush = new SolidBrush(Color.FromArgb(46, 38, 34)))
            using (var borderPen = new Pen(Color.FromArgb(240, 200, 90), 2f))
            using (var titleFont = new Font("Consolas", 20F, FontStyle.Bold))
            using (var infoFont = new Font("Segoe UI", 10.5F, FontStyle.Regular))
            using (var titleBrush = new SolidBrush(Color.FromArgb(240, 200, 90)))
            using (var textBrush = new SolidBrush(Color.Gainsboro))
            using (var centerFormat = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.FillRectangle(dimBrush, 0, 0, LevelConfig.ArenaWidth, LevelConfig.ArenaHeight);

                var box = new Rectangle(220, 225, 360, 130);
                g.FillRectangle(boxBrush, box);
                g.DrawRectangle(borderPen, box);

                g.DrawString("OYUN DURAKLATILDI", titleFont, titleBrush, LevelConfig.ArenaWidth / 2f, box.Y + 26, centerFormat);
                g.DrawString("Devam etmek için P veya Esc tuşuna basın.",
                    infoFont, textBrush, LevelConfig.ArenaWidth / 2f, box.Y + 76, centerFormat);
            }
        }
    }
}
