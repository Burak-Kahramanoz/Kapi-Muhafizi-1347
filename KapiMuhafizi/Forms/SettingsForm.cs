using System;
using System.Windows.Forms;
using KapiMuhafizi.Game;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Forms
{
    public partial class SettingsForm : Form
    {
        private AppSettings settings;

        public AppSettings Settings
        {
            get { return settings; }
        }

        public SettingsForm()
        {
            InitializeComponent();
        }

        public SettingsForm(AppSettings currentSettings) : this()
        {
            // İptal edilirse mevcut ayar bozulmasın diye kopya üzerinde çalışılır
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
