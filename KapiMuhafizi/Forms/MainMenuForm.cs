using System;
using System.Windows.Forms;
using KapiMuhafizi.Data;
using KapiMuhafizi.Models;
using KapiMuhafizi.Services;

namespace KapiMuhafizi.Forms
{
    /// <summary>
    /// Ana menü. Giriş yapan kullanıcı kurucu ile gelir; diğer formlara buradan veri aktarılır.
    /// </summary>
    public partial class MainMenuForm : Form
    {
        private readonly User currentUser;
        private AppSettings settings;

        /// <summary>"Hesap → Çıkış Yap" seçildiyse true olur; Program giriş ekranına döner.</summary>
        public bool LogoutRequested { get; private set; }

        // Designer için parametresiz kurucu: yalnızca arayüzü hazırlar.
        public MainMenuForm()
        {
            InitializeComponent();
        }

        public MainMenuForm(User user) : this()
        {
            currentUser = user;
            settings = SettingsService.Load();
            lblWelcome.Text = "Hoş geldin, " + user.Username + "!";
        }

        private void NewGame_Click(object sender, EventArgs e)
        {
            using (var gameForm = new GameForm(currentUser, settings))
            {
                DialogResult dialogResult = gameForm.ShowDialog(this);

                // Skoru yalnızca tamamlanmış oyunlarda (DialogResult.OK ve Result doluysa) kaydet
                if (dialogResult == DialogResult.OK && gameForm.Result != null)
                {
                    GameResult result = gameForm.Result;
                    result.UserId = currentUser.Id;
                    result.Username = currentUser.Username;

                    try
                    {
                        ScoreRepository.Save(result);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Skor veritabanına kaydedilemedi:\n" + ex.Message,
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    string outcome = result.Won ? "Kale Kurtuldu!" : "Kapı Düştü!";
                    lblLastResult.Text = string.Format(
                        "Son Oyun: {0} | Seviye: {1} | Puan: {2} | Öldürülen: {3} | İçeri Geçen: {4}",
                        outcome, result.Level, result.Score, result.ZombiesKilled, result.ZombiesPassed);
                }
            }
        }

        private void Scoreboard_Click(object sender, EventArgs e)
        {
            using (var scoreboard = new ScoreboardForm(currentUser))
            {
                scoreboard.ShowDialog(this);
            }
        }

        private void menuExportCsv_Click(object sender, EventArgs e)
        {
            CsvExporter.ExportUserScoresWithDialog(this, currentUser);
        }

        private void Settings_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm(settings))
            {
                if (settingsForm.ShowDialog(this) == DialogResult.OK)
                {
                    settings = settingsForm.Settings;
                    try
                    {
                        SettingsService.Save(settings);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this, "Ayarlar kaydedilirken hata oluştu:\n" + ex.Message,
                            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            LogoutRequested = false;
            Close();
        }

        private void menuHowToPlay_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this,
                "AMAÇ: Ekranın üstünden gelen zombileri kale kapısına ulaşmadan durdur.\n\n" +
                "KONTROLLER\n" +
                "  W A S D / Yön tuşları : Muhafızı hareket ettir\n" +
                "  Fare                  : Nişan al\n" +
                "  Sol tık               : Saldır\n" +
                "  1 / 2                 : Kılıç / Ok seç\n" +
                "  P veya Esc            : Duraklat / Devam\n\n" +
                "SİLAHLAR\n" +
                "  Kılıç: Önündeki tüm zombilere 2 hasar (0,4 sn bekleme)\n" +
                "  Ok: Fare yönüne ok atar, 1 hasar (0,6 sn bekleme)\n\n" +
                "PUAN\n" +
                "  Normal zombi +10, hızlı zombi +20\n" +
                "  Kapıdan geçen zombi puan düşürür ve kapıya hasar verir.\n" +
                "  Seviye sonunda kalan kapı canının 2 katı bonus kazanılır.\n\n" +
                "3 seviyeyi tamamla ve kaleyi kurtar! Kapının canı biterse oyun kaybedilir.",
                "Nasıl Oynanır", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this,
                "Kapı Muhafızı 1347\n" +
                "Piksel tarzı ortaçağ zombi savunma oyunu\n\n" +
                "Görsel Programlama (2026-2027 Güz) bireysel proje ödevi\n" +
                "C# Windows Forms (.NET Framework 4.8) + SQLite",
                "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
