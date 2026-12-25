using System;
using System.Windows.Forms;
using KapiMuhafizi.Game;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Forms
{
    /// <summary>
    /// Ayarlar formu. Gelen ayarların kopyası düzenlenir; "Kaydet" ile DialogResult.OK döner
    /// ve güncel ayarlar Settings özelliğinden okunur.
    /// </summary>
    public partial class SettingsForm : Form
    {
        private AppSettings settings;

        /// <summary>Formda düzenlenmiş ayarlar (DialogResult.OK sonrası okunur).</summary>
        public AppSettings Settings
        {
            get { return settings; }
        }

        // Designer için parametresiz kurucu.
        public SettingsForm()
        {
            InitializeComponent();
        }

        public SettingsForm(AppSettings currentSettings) : this()
        {
            // Asıl nesneyi bozmamak için kopya üzerinde çalış; "İptal" denirse değişiklik kaybolur.
            settings = currentSettings.Clone();

            cmbStartWeapon.SelectedIndex = settings.StartWeapon == WeaponType.Bow ? 1 : 0;
            cmbDifficulty.SelectedIndex = settings.Difficulty == Difficulty.Easy ? 0 : 1;
            chkSound.Checked = settings.SoundOn;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            settings.StartWeapon = cmbStartWeapon.SelectedIndex == 1 ? WeaponType.Bow : WeaponType.Sword;
            settings.Difficulty = cmbDifficulty.SelectedIndex == 0 ? Difficulty.Easy : Difficulty.Normal;
            settings.SoundOn = chkSound.Checked;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
