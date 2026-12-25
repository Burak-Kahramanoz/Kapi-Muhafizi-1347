namespace KapiMuhafizi.Forms
{
    partial class SettingsForm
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
            this.lblStartWeapon = new System.Windows.Forms.Label();
            this.cmbStartWeapon = new System.Windows.Forms.ComboBox();
            this.lblDifficulty = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.chkSound = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblFileInfo = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblStartWeapon
            // 
            this.lblStartWeapon.AutoSize = true;
            this.lblStartWeapon.Location = new System.Drawing.Point(20, 23);
            this.lblStartWeapon.Name = "lblStartWeapon";
            this.lblStartWeapon.Size = new System.Drawing.Size(87, 13);
            this.lblStartWeapon.TabIndex = 0;
            this.lblStartWeapon.Text = "Başlangıç silahı:";
            // 
            // cmbStartWeapon
            // 
            this.cmbStartWeapon.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStartWeapon.FormattingEnabled = true;
            this.cmbStartWeapon.Items.AddRange(new object[] {
            "Kılıç",
            "Ok"});
            this.cmbStartWeapon.Location = new System.Drawing.Point(130, 20);
            this.cmbStartWeapon.Name = "cmbStartWeapon";
            this.cmbStartWeapon.Size = new System.Drawing.Size(190, 21);
            this.cmbStartWeapon.TabIndex = 1;
            // 
            // lblDifficulty
            // 
            this.lblDifficulty.AutoSize = true;
            this.lblDifficulty.Location = new System.Drawing.Point(20, 58);
            this.lblDifficulty.Name = "lblDifficulty";
            this.lblDifficulty.Size = new System.Drawing.Size(40, 13);
            this.lblDifficulty.TabIndex = 2;
            this.lblDifficulty.Text = "Zorluk:";
            // 
            // cmbDifficulty
            // 
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.FormattingEnabled = true;
            this.cmbDifficulty.Items.AddRange(new object[] {
            "Kolay (zombi hızı 0,8x)",
            "Normal (zombi hızı 1,0x)"});
            this.cmbDifficulty.Location = new System.Drawing.Point(130, 55);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(190, 21);
            this.cmbDifficulty.TabIndex = 3;
            // 
            // chkSound
            // 
            this.chkSound.AutoSize = true;
            this.chkSound.Location = new System.Drawing.Point(130, 90);
            this.chkSound.Name = "chkSound";
            this.chkSound.Size = new System.Drawing.Size(110, 17);
            this.chkSound.TabIndex = 4;
            this.chkSound.Text = "Ses efektleri açık";
            this.chkSound.UseVisualStyleBackColor = true;
            this.chkSound.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(150, 150);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(82, 28);
            this.btnSave.TabIndex = 5;
            this.btnSave.Text = "Kaydet";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(238, 150);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(82, 28);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "İptal";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // lblFileInfo
            // 
            this.lblFileInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblFileInfo.Location = new System.Drawing.Point(20, 118);
            this.lblFileInfo.Name = "lblFileInfo";
            this.lblFileInfo.Size = new System.Drawing.Size(300, 18);
            this.lblFileInfo.TabIndex = 7;
            this.lblFileInfo.Text = "Ayarlar uygulama klasöründeki settings.json dosyasına kaydedilir.";
            // 
            // SettingsForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(344, 196);
            this.Controls.Add(this.lblFileInfo);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkSound);
            this.Controls.Add(this.cmbDifficulty);
            this.Controls.Add(this.lblDifficulty);
            this.Controls.Add(this.cmbStartWeapon);
            this.Controls.Add(this.lblStartWeapon);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ayarlar";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStartWeapon;
        private System.Windows.Forms.ComboBox cmbStartWeapon;
        private System.Windows.Forms.Label lblDifficulty;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.CheckBox chkSound;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblFileInfo;
    }
}
