namespace KapiMuhafizi.Forms
{
    partial class MainMenuForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuGame = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNewGame = new System.Windows.Forms.ToolStripMenuItem();
            this.menuGameSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuScores = new System.Windows.Forms.ToolStripMenuItem();
            this.menuScoreboard = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExportCsv = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSettingsRoot = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAccount = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHowToPlay = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblStory = new System.Windows.Forms.Label();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.btnScoreboard = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.lblLastResult = new System.Windows.Forms.Label();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuGame,
            this.menuScores,
            this.menuSettingsRoot,
            this.menuAccount,
            this.menuHelp});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(544, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // menuGame
            // 
            this.menuGame.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuNewGame,
            this.menuGameSeparator,
            this.menuExit});
            this.menuGame.Name = "menuGame";
            this.menuGame.Size = new System.Drawing.Size(44, 20);
            this.menuGame.Text = "Oyun";
            // 
            // menuNewGame
            // 
            this.menuNewGame.Name = "menuNewGame";
            this.menuNewGame.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.menuNewGame.Size = new System.Drawing.Size(170, 22);
            this.menuNewGame.Text = "Yeni Oyun";
            this.menuNewGame.Click += new System.EventHandler(this.NewGame_Click);
            // 
            // menuGameSeparator
            // 
            this.menuGameSeparator.Name = "menuGameSeparator";
            this.menuGameSeparator.Size = new System.Drawing.Size(167, 6);
            // 
            // menuExit
            // 
            this.menuExit.Name = "menuExit";
            this.menuExit.Size = new System.Drawing.Size(170, 22);
            this.menuExit.Text = "Çıkış";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            // 
            // menuScores
            // 
            this.menuScores.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuScoreboard,
            this.menuExportCsv});
            this.menuScores.Name = "menuScores";
            this.menuScores.Size = new System.Drawing.Size(55, 20);
            this.menuScores.Text = "Skorlar";
            // 
            // menuScoreboard
            // 
            this.menuScoreboard.Name = "menuScoreboard";
            this.menuScoreboard.Size = new System.Drawing.Size(160, 22);
            this.menuScoreboard.Text = "Skor Tablosu";
            this.menuScoreboard.Click += new System.EventHandler(this.Scoreboard_Click);
            // 
            // menuExportCsv
            // 
            this.menuExportCsv.Name = "menuExportCsv";
            this.menuExportCsv.Size = new System.Drawing.Size(160, 22);
            this.menuExportCsv.Text = "CSV\'ye Aktar";
            this.menuExportCsv.Click += new System.EventHandler(this.menuExportCsv_Click);
            // 
            // menuSettingsRoot
            // 
            this.menuSettingsRoot.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuSettings});
            this.menuSettingsRoot.Name = "menuSettingsRoot";
            this.menuSettingsRoot.Size = new System.Drawing.Size(56, 20);
            this.menuSettingsRoot.Text = "Ayarlar";
            // 
            // menuSettings
            // 
            this.menuSettings.Name = "menuSettings";
            this.menuSettings.Size = new System.Drawing.Size(160, 22);
            this.menuSettings.Text = "Ayarlar";
            this.menuSettings.Click += new System.EventHandler(this.Settings_Click);
            // 
            // menuAccount
            // 
            this.menuAccount.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLogout});
            this.menuAccount.Name = "menuAccount";
            this.menuAccount.Size = new System.Drawing.Size(50, 20);
            this.menuAccount.Text = "Hesap";
            // 
            // menuLogout
            // 
            this.menuLogout.Name = "menuLogout";
            this.menuLogout.Size = new System.Drawing.Size(160, 22);
            this.menuLogout.Text = "Çıkış Yap";
            this.menuLogout.Click += new System.EventHandler(this.menuLogout_Click);
            // 
            // menuHelp
            // 
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHowToPlay,
            this.menuAbout});
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Size = new System.Drawing.Size(51, 20);
            this.menuHelp.Text = "Yardım";
            // 
            // menuHowToPlay
            // 
            this.menuHowToPlay.Name = "menuHowToPlay";
            this.menuHowToPlay.Size = new System.Drawing.Size(160, 22);
            this.menuHowToPlay.Text = "Nasıl Oynanır";
            this.menuHowToPlay.Click += new System.EventHandler(this.menuHowToPlay_Click);
            // 
            // menuAbout
            // 
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Size = new System.Drawing.Size(160, 22);
            this.menuAbout.Text = "Hakkında";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(200)))), ((int)(((byte)(90)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 36);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(520, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Kapı Muhafızı 1347";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(12, 82);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(520, 26);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Hoş geldin, muhafız!";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblStory
            // 
            this.lblStory.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblStory.Location = new System.Drawing.Point(40, 112);
            this.lblStory.Name = "lblStory";
            this.lblStory.Size = new System.Drawing.Size(464, 48);
            this.lblStory.TabIndex = 3;
            this.lblStory.Text = "Yıl 1347. Salgın tüm diyarı sardı ve ölüler yeniden ayağa kalktı. Kalenin kapısını" +
    " kılıcın ve okunla son zombiye kadar koru!";
            this.lblStory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnNewGame
            // 
            this.btnNewGame.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnNewGame.Location = new System.Drawing.Point(182, 172);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(180, 40);
            this.btnNewGame.TabIndex = 4;
            this.btnNewGame.Text = "Yeni Oyun";
            this.btnNewGame.UseVisualStyleBackColor = true;
            this.btnNewGame.Click += new System.EventHandler(this.NewGame_Click);
            // 
            // btnScoreboard
            // 
            this.btnScoreboard.Location = new System.Drawing.Point(182, 220);
            this.btnScoreboard.Name = "btnScoreboard";
            this.btnScoreboard.Size = new System.Drawing.Size(180, 32);
            this.btnScoreboard.TabIndex = 5;
            this.btnScoreboard.Text = "Skor Tablosu";
            this.btnScoreboard.UseVisualStyleBackColor = true;
            this.btnScoreboard.Click += new System.EventHandler(this.Scoreboard_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.Location = new System.Drawing.Point(182, 258);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(180, 32);
            this.btnSettings.TabIndex = 6;
            this.btnSettings.Text = "Ayarlar";
            this.btnSettings.UseVisualStyleBackColor = true;
            this.btnSettings.Click += new System.EventHandler(this.Settings_Click);
            // 
            // lblLastResult
            // 
            this.lblLastResult.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(200)))), ((int)(((byte)(90)))));
            this.lblLastResult.Location = new System.Drawing.Point(12, 304);
            this.lblLastResult.Name = "lblLastResult";
            this.lblLastResult.Size = new System.Drawing.Size(520, 40);
            this.lblLastResult.TabIndex = 7;
            this.lblLastResult.Text = "Henüz bu oturumda oyun oynanmadı.";
            this.lblLastResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // MainMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(38)))), ((int)(((byte)(34)))));
            this.ClientSize = new System.Drawing.Size(544, 361);
            this.Controls.Add(this.lblLastResult);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btnScoreboard);
            this.Controls.Add(this.btnNewGame);
            this.Controls.Add(this.lblStory);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.menuStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip;
            this.MaximizeBox = false;
            this.Name = "MainMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kapı Muhafızı 1347 - Ana Menü";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuGame;
        private System.Windows.Forms.ToolStripMenuItem menuNewGame;
        private System.Windows.Forms.ToolStripSeparator menuGameSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuScores;
        private System.Windows.Forms.ToolStripMenuItem menuScoreboard;
        private System.Windows.Forms.ToolStripMenuItem menuExportCsv;
        private System.Windows.Forms.ToolStripMenuItem menuSettingsRoot;
        private System.Windows.Forms.ToolStripMenuItem menuSettings;
        private System.Windows.Forms.ToolStripMenuItem menuAccount;
        private System.Windows.Forms.ToolStripMenuItem menuLogout;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuHowToPlay;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblStory;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Button btnScoreboard;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Label lblLastResult;
    }
}
