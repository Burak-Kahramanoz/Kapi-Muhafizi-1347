using System;
using System.Windows.Forms;
using KapiMuhafizi.Data;
using KapiMuhafizi.Forms;

namespace KapiMuhafizi
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın giriş noktası.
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

            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Hoş geldin, " + loginForm.LoggedInUser.Username + "!", "Giriş");
                }
            }
        }
    }
}
