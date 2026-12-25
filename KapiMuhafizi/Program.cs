using System;
using System.Windows.Forms;
using KapiMuhafizi.Data;
using KapiMuhafizi.Forms;
using KapiMuhafizi.Models;

namespace KapiMuhafizi
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası.
        /// Akış: LoginForm → MainMenuForm. "Çıkış Yap" seçilirse tekrar LoginForm açılır.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Veritabanı yoksa oluştur.
            try
            {
                DatabaseHelper.Initialize();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı açılamadı:\n" + ex.Message, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                User user;
                using (var loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return; // Giriş penceresi kapatıldı: uygulamadan çık.
                    }
                    user = loginForm.LoggedInUser;
                }

                // Kullanıcı nesnesi ana menüye kurucu (constructor) ile aktarılır.
                using (var mainMenu = new MainMenuForm(user))
                {
                    mainMenu.ShowDialog();
                    if (!mainMenu.LogoutRequested)
                    {
                        return; // "Çıkış" seçildi: uygulamayı kapat.
                    }
                }
            }
        }
    }
}
