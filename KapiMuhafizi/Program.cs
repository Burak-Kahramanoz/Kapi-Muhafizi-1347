using System;
using System.Windows.Forms;
using KapiMuhafizi.Data;
using KapiMuhafizi.Forms;
using KapiMuhafizi.Models;

namespace KapiMuhafizi
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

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

            // Çıkış Yap seçildiğinde tekrar giriş ekranına dönebilmek için döngü
            while (true)
            {
                User user;
                using (var loginForm = new LoginForm())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                    user = loginForm.LoggedInUser;
                }

                using (var mainMenu = new MainMenuForm(user))
                {
                    mainMenu.ShowDialog();
                    if (!mainMenu.LogoutRequested)
                    {
                        return;
                    }
                }
            }
        }
    }
}
