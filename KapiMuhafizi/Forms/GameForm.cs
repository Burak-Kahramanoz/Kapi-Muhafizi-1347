using System.Windows.Forms;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Forms
{
    /// <summary>
    /// Oyunun oynandığı form. Oyun bitince sonuç Result özelliğinden okunur.
    /// </summary>
    public partial class GameForm : Form
    {
        private readonly User currentUser;
        private readonly AppSettings settings;

        /// <summary>Oyun tamamlanınca dolar; yarıda kalırsa null kalır.</summary>
        public GameResult Result { get; private set; }

        // Designer için parametresiz kurucu.
        public GameForm()
        {
            InitializeComponent();
        }

        public GameForm(User user, AppSettings settings) : this()
        {
            currentUser = user;
            this.settings = settings;
        }
    }
}
