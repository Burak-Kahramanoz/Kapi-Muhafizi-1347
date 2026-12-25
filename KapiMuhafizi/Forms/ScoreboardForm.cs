using System.Windows.Forms;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Forms
{
    /// <summary>
    /// Kullanıcının skorlarını, genel en iyi 10'u ve grafikleri gösterir.
    /// </summary>
    public partial class ScoreboardForm : Form
    {
        private readonly User currentUser;

        // Designer için parametresiz kurucu.
        public ScoreboardForm()
        {
            InitializeComponent();
        }

        public ScoreboardForm(User user) : this()
        {
            currentUser = user;
            Text = "Skor Tablosu - " + user.Username;
        }
    }
}
