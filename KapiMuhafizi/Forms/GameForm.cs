using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using KapiMuhafizi.Assets;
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
        private float animClockSec;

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

            PixelSprites.EnsureInitialized();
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

            if (!engine.IsPaused && Result == null)
            {
                animClockSec += dt;
            }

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
            PixelSprites.EnsureInitialized();

            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;

            GraphicsState state = g.Save();
            g.TranslateTransform(0, HudHeight);
            g.SetClip(new Rectangle(0, 0, LevelConfig.ArenaWidth, LevelConfig.ArenaHeight));

            // Piksel zemin, kale yolu ve surlar
            g.DrawImage(PixelSprites.ArenaBackdrop, 0, 0, LevelConfig.ArenaWidth, LevelConfig.ArenaHeight);

            if (engine != null)
            {
                DrawGate(g, engine.Gate);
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

        private static void DrawGate(Graphics g, Gate gate)
        {
            Bitmap gateSprite;
            if (gate.IsDestroyed)
            {
                gateSprite = PixelSprites.GateBroken;
            }
            else if (gate.Hp <= gate.MaxHp / 2)
            {
                gateSprite = PixelSprites.GateDamaged;
            }
            else
            {
                gateSprite = PixelSprites.GateIntact;
            }

            // Kapı görseli gerçek çarpışma kutusu (Gate.OpeningBounds) ile birebir örtüşür
            g.DrawImage(gateSprite, gate.OpeningBounds);
        }

        private void DrawZombies(Graphics g)
        {
            int animFrame = ((int)(animClockSec * 5f)) % 2;

            using (var hpBackBrush = new SolidBrush(Color.FromArgb(40, 22, 22)))
            using (var hpNormalBrush = new SolidBrush(Color.FromArgb(118, 214, 92)))
            using (var hpFastBrush = new SolidBrush(Color.FromArgb(236, 82, 72)))
            {
                foreach (Zombie zombie in engine.Zombies)
                {
                    Rectangle bounds = zombie.Bounds;
                    Bitmap sprite;
                    if (zombie.Type == ZombieType.Fast)
                    {
                        sprite = animFrame == 0 ? PixelSprites.FastZombieFrame0 : PixelSprites.FastZombieFrame1;
                    }
                    else
                    {
                        sprite = animFrame == 0 ? PixelSprites.NormalZombieFrame0 : PixelSprites.NormalZombieFrame1;
                    }

                    g.DrawImage(sprite, bounds);

                    // Piksel can çubuğu
                    int barW = bounds.Width;
                    int barY = bounds.Y - 6;
                    float hpRatio = zombie.MaxHp > 0 ? (float)zombie.Hp / zombie.MaxHp : 0f;
                    Brush fillBrush = zombie.Type == ZombieType.Fast ? hpFastBrush : hpNormalBrush;
                    g.FillRectangle(hpBackBrush, bounds.X, barY, barW, 4);
                    g.FillRectangle(fillBrush, bounds.X, barY, (int)Math.Round(barW * hpRatio), 4);
                }
            }
        }

        private void DrawPlayer(Graphics g, Player player)
        {
            bool isMoving = engine != null && (engine.MoveUp || engine.MoveDown || engine.MoveLeft || engine.MoveRight);
            int frame = isMoving ? (((int)(animClockSec * 7f)) % 2) : 0;
            Bitmap guardSprite = frame == 0 ? PixelSprites.GuardFrame0 : PixelSprites.GuardFrame1;

            // Muhafız piksel görseli (16x16 -> 32x32 NearestNeighbor)
            g.DrawImage(guardSprite, player.Bounds);

            // Seçili silahı nişan yönünde muhafızın elinde çiz (kılıç savrulurken savurma efekti çizilir)
            if (player.SelectedWeapon == WeaponType.Sword && engine != null && engine.IsSwordEffectActive)
            {
                return;
            }

            Bitmap weaponSprite = player.SelectedWeapon == WeaponType.Bow
                ? PixelSprites.BowSprite
                : PixelSprites.SwordSprite;
            float angleDeg = (float)(player.AimAngle * 180.0 / Math.PI);
            float handDist = 18f;
            float weaponX = player.X + (float)Math.Cos(player.AimAngle) * handDist;
            float weaponY = player.Y + (float)Math.Sin(player.AimAngle) * handDist;

            DrawRotatedPixelSprite(g, weaponSprite, weaponX, weaponY, angleDeg, 24, 24);
        }

        private void DrawArrows(Graphics g)
        {
            foreach (Arrow arrow in engine.Arrows)
            {
                float angleDeg = (float)(arrow.Angle * 180.0 / Math.PI);
                DrawRotatedPixelSprite(g, PixelSprites.ArrowSprite, arrow.X, arrow.Y, angleDeg, 24, 11);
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

            using (var slashOuter = new Pen(Color.FromArgb(225, 245, 248, 255), 4f))
            using (var slashGold = new Pen(Color.FromArgb(190, 240, 200, 90), 2f))
            {
                g.DrawArc(slashOuter, box.X + 4, box.Y + 4, box.Width - 8, box.Height - 8, deg - 58f, 116f);
                g.DrawArc(slashGold, box.X + 8, box.Y + 8, box.Width - 16, box.Height - 16, deg - 50f, 100f);
            }

            float swordCenterX = box.X + box.Width / 2f;
            float swordCenterY = box.Y + box.Height / 2f;
            DrawRotatedPixelSprite(g, PixelSprites.SwordSprite, swordCenterX, swordCenterY, deg + 25f, 32, 32);
        }

        private static void DrawRotatedPixelSprite(Graphics g, Bitmap sprite, float centerX, float centerY,
            float angleDegrees, int drawWidth, int drawHeight)
        {
            GraphicsState saved = g.Save();
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.TranslateTransform(centerX, centerY);
            g.RotateTransform(angleDegrees);
            g.DrawImage(sprite, -drawWidth / 2f, -drawHeight / 2f, drawWidth, drawHeight);
            g.Restore(saved);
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
