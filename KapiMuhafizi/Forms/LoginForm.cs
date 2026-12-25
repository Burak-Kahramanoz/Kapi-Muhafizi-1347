using System;
using System.Windows.Forms;
using KapiMuhafizi.Data;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Forms
{
    /// <summary>
    /// Kullanıcı girişi ve kaydı. Başarılı girişte LoggedInUser doldurulur ve DialogResult.OK döner.
    /// </summary>
    public partial class LoginForm : Form
    {
        private const int MinUsernameLength = 3;
        private const int MinPasswordLength = 6;

        /// <summary>Başarılı girişten sonra ana menüye aktarılacak kullanıcı.</summary>
        public User LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            try
            {
                Cursor = Cursors.WaitCursor;

                if (!UserRepository.UsernameExists(username))
                {
                    ShowWarning("Bu kullanıcı adıyla kayıtlı bir hesap bulunamadı. Önce kayıt olun.");
                    return;
                }

                User user = UserRepository.Login(username, txtPassword.Text);
                if (user == null)
                {
                    ShowWarning("Şifre hatalı. Lütfen tekrar deneyin.");
                    txtPassword.SelectAll();
                    txtPassword.Focus();
                    return;
                }

                LoggedInUser = user;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowError("Giriş sırasında bir hata oluştu:\n" + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
            {
                return;
            }

            string username = txtUsername.Text.Trim();
            try
            {
                Cursor = Cursors.WaitCursor;

                if (!UserRepository.Register(username, txtPassword.Text))
                {
                    ShowWarning("Bu kullanıcı adı zaten alınmış. Başka bir ad deneyin.");
                    txtUsername.SelectAll();
                    txtUsername.Focus();
                    return;
                }

                MessageBox.Show(this, "Kayıt başarılı! Şimdi \"Giriş Yap\" ile oyuna girebilirsiniz.",
                    "Kayıt Ol", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                ShowError("Kayıt sırasında bir hata oluştu:\n" + ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        /// <summary>Boş alan ve uzunluk kontrolleri.</summary>
        private bool ValidateInputs()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                ShowWarning("Kullanıcı adı ve şifre boş bırakılamaz.");
                (username.Length == 0 ? txtUsername : txtPassword).Focus();
                return false;
            }

            if (username.Length < MinUsernameLength)
            {
                ShowWarning("Kullanıcı adı en az " + MinUsernameLength + " karakter olmalıdır.");
                txtUsername.Focus();
                return false;
            }

            if (password.Length < MinPasswordLength)
            {
                ShowWarning("Şifre en az " + MinPasswordLength + " karakter olmalıdır.");
                txtPassword.Focus();
                return false;
            }

            return true;
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
