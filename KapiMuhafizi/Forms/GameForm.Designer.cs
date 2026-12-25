namespace KapiMuhafizi.Forms
{
    partial class GameForm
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
            this.components = new System.ComponentModel.Container();
            this.pnlHud = new System.Windows.Forms.Panel();
            this.lblUser = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.lblGateTitle = new System.Windows.Forms.Label();
            this.pnlGateBar = new System.Windows.Forms.Panel();
            this.lblGateHp = new System.Windows.Forms.Label();
            this.lblWeapon = new System.Windows.Forms.Label();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlHud.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHud
            // 
            this.pnlHud.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(28)))), ((int)(((byte)(26)))));
            this.pnlHud.Controls.Add(this.lblRemaining);
            this.pnlHud.Controls.Add(this.lblWeapon);
            this.pnlHud.Controls.Add(this.lblGateHp);
            this.pnlHud.Controls.Add(this.pnlGateBar);
            this.pnlHud.Controls.Add(this.lblGateTitle);
            this.pnlHud.Controls.Add(this.lblScore);
            this.pnlHud.Controls.Add(this.lblLevel);
            this.pnlHud.Controls.Add(this.lblUser);
            this.pnlHud.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHud.Location = new System.Drawing.Point(0, 0);
            this.pnlHud.Name = "pnlHud";
            this.pnlHud.Size = new System.Drawing.Size(800, 40);
            this.pnlHud.TabIndex = 0;
            this.pnlHud.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlHud_MouseMove);
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(200)))), ((int)(((byte)(90)))));
            this.lblUser.Location = new System.Drawing.Point(10, 12);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(68, 15);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "Muhafız: -";
            // 
            // lblLevel
            // 
            this.lblLevel.AutoSize = true;
            this.lblLevel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLevel.ForeColor = System.Drawing.Color.White;
            this.lblLevel.Location = new System.Drawing.Point(135, 12);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Size = new System.Drawing.Size(113, 15);
            this.lblLevel.TabIndex = 1;
            this.lblLevel.Text = "Level 1: Köy Girişi";
            // 
            // lblScore
            // 
            this.lblScore.AutoSize = true;
            this.lblScore.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblScore.ForeColor = System.Drawing.Color.LightGoldenrodYellow;
            this.lblScore.Location = new System.Drawing.Point(285, 12);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(48, 15);
            this.lblScore.TabIndex = 2;
            this.lblScore.Text = "Puan: 0";
            // 
            // lblGateTitle
            // 
            this.lblGateTitle.AutoSize = true;
            this.lblGateTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblGateTitle.ForeColor = System.Drawing.Color.White;
            this.lblGateTitle.Location = new System.Drawing.Point(378, 12);
            this.lblGateTitle.Name = "lblGateTitle";
            this.lblGateTitle.Size = new System.Drawing.Size(34, 15);
            this.lblGateTitle.TabIndex = 3;
            this.lblGateTitle.Text = "Kapı:";
            // 
            // pnlGateBar
            // 
            this.pnlGateBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(55)))), ((int)(((byte)(52)))));
            this.pnlGateBar.Location = new System.Drawing.Point(416, 12);
            this.pnlGateBar.Name = "pnlGateBar";
            this.pnlGateBar.Size = new System.Drawing.Size(96, 16);
            this.pnlGateBar.TabIndex = 4;
            this.pnlGateBar.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlGateBar_Paint);
            // 
            // lblGateHp
            // 
            this.lblGateHp.AutoSize = true;
            this.lblGateHp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lblGateHp.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblGateHp.Location = new System.Drawing.Point(516, 12);
            this.lblGateHp.Name = "lblGateHp";
            this.lblGateHp.Size = new System.Drawing.Size(49, 15);
            this.lblGateHp.TabIndex = 5;
            this.lblGateHp.Text = "100/100";
            // 
            // lblWeapon
            // 
            this.lblWeapon.AutoSize = true;
            this.lblWeapon.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblWeapon.ForeColor = System.Drawing.Color.LightSkyBlue;
            this.lblWeapon.Location = new System.Drawing.Point(578, 12);
            this.lblWeapon.Name = "lblWeapon";
            this.lblWeapon.Size = new System.Drawing.Size(70, 15);
            this.lblWeapon.TabIndex = 6;
            this.lblWeapon.Text = "Silah: Kılıç";
            // 
            // lblRemaining
            // 
            this.lblRemaining.AutoSize = true;
            this.lblRemaining.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRemaining.ForeColor = System.Drawing.Color.LightCoral;
            this.lblRemaining.Location = new System.Drawing.Point(710, 12);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Size = new System.Drawing.Size(58, 15);
            this.lblRemaining.TabIndex = 7;
            this.lblRemaining.Text = "Kalan: 15";
            // 
            // gameTimer
            // 
            this.gameTimer.Interval = 16;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(68)))), ((int)(((byte)(46)))));
            this.ClientSize = new System.Drawing.Size(800, 640);
            this.Controls.Add(this.pnlHud);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Kapı Muhafızı 1347";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.GameForm_FormClosing);
            this.Load += new System.EventHandler(this.GameForm_Load);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.GameForm_Paint);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GameForm_KeyDown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.GameForm_KeyUp);
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.GameForm_MouseDown);
            this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.GameForm_MouseMove);
            this.pnlHud.ResumeLayout(false);
            this.pnlHud.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHud;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblGateTitle;
        private System.Windows.Forms.Panel pnlGateBar;
        private System.Windows.Forms.Label lblGateHp;
        private System.Windows.Forms.Label lblWeapon;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Timer gameTimer;
    }
}
