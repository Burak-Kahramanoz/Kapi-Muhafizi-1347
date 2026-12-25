namespace KapiMuhafizi.Forms
{
    partial class ScoreboardForm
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.grpUserScores = new System.Windows.Forms.GroupBox();
            this.dgvUserScores = new System.Windows.Forms.DataGridView();
            this.grpTopScores = new System.Windows.Forms.GroupBox();
            this.dgvTopScores = new System.Windows.Forms.DataGridView();
            this.grpRecentChart = new System.Windows.Forms.GroupBox();
            this.lblNoRecentData = new System.Windows.Forms.Label();
            this.chartRecentScores = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.grpLevelChart = new System.Windows.Forms.GroupBox();
            this.lblNoLevelData = new System.Windows.Forms.Label();
            this.chartKillsByLevel = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.grpUserScores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserScores)).BeginInit();
            this.grpTopScores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopScores)).BeginInit();
            this.grpRecentChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartRecentScores)).BeginInit();
            this.grpLevelChart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartKillsByLevel)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Consolas", 15F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(200)))), ((int)(((byte)(90)))));
            this.lblHeader.Location = new System.Drawing.Point(14, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(274, 23);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Skor Tablosu ve İstatistikler";
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(236)))), ((int)(((byte)(228)))));
            this.btnExportCsv.ForeColor = System.Drawing.Color.Black;
            this.btnExportCsv.Location = new System.Drawing.Point(752, 10);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(115, 28);
            this.btnExportCsv.TabIndex = 1;
            this.btnExportCsv.Text = "CSV\'ye Aktar";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(236)))), ((int)(((byte)(228)))));
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.ForeColor = System.Drawing.Color.Black;
            this.btnClose.Location = new System.Drawing.Point(875, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 28);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Kapat";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // grpUserScores
            // 
            this.grpUserScores.Controls.Add(this.dgvUserScores);
            this.grpUserScores.ForeColor = System.Drawing.Color.White;
            this.grpUserScores.Location = new System.Drawing.Point(14, 44);
            this.grpUserScores.Name = "grpUserScores";
            this.grpUserScores.Size = new System.Drawing.Size(472, 265);
            this.grpUserScores.TabIndex = 3;
            this.grpUserScores.TabStop = false;
            this.grpUserScores.Text = "Benim Skorlarım";
            // 
            // dgvUserScores
            // 
            this.dgvUserScores.AllowUserToAddRows = false;
            this.dgvUserScores.AllowUserToDeleteRows = false;
            this.dgvUserScores.AllowUserToResizeRows = false;
            this.dgvUserScores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUserScores.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.dgvUserScores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvUserScores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUserScores.ForeColor = System.Drawing.Color.Black;
            this.dgvUserScores.Location = new System.Drawing.Point(3, 16);
            this.dgvUserScores.MultiSelect = false;
            this.dgvUserScores.Name = "dgvUserScores";
            this.dgvUserScores.ReadOnly = true;
            this.dgvUserScores.RowHeadersVisible = false;
            this.dgvUserScores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUserScores.Size = new System.Drawing.Size(466, 246);
            this.dgvUserScores.TabIndex = 0;
            // 
            // grpTopScores
            // 
            this.grpTopScores.Controls.Add(this.dgvTopScores);
            this.grpTopScores.ForeColor = System.Drawing.Color.White;
            this.grpTopScores.Location = new System.Drawing.Point(498, 44);
            this.grpTopScores.Name = "grpTopScores";
            this.grpTopScores.Size = new System.Drawing.Size(472, 265);
            this.grpTopScores.TabIndex = 4;
            this.grpTopScores.TabStop = false;
            this.grpTopScores.Text = "Genel En Yüksek 10 Skor";
            // 
            // dgvTopScores
            // 
            this.dgvTopScores.AllowUserToAddRows = false;
            this.dgvTopScores.AllowUserToDeleteRows = false;
            this.dgvTopScores.AllowUserToResizeRows = false;
            this.dgvTopScores.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopScores.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(246)))), ((int)(((byte)(242)))));
            this.dgvTopScores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopScores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTopScores.ForeColor = System.Drawing.Color.Black;
            this.dgvTopScores.Location = new System.Drawing.Point(3, 16);
            this.dgvTopScores.MultiSelect = false;
            this.dgvTopScores.Name = "dgvTopScores";
            this.dgvTopScores.ReadOnly = true;
            this.dgvTopScores.RowHeadersVisible = false;
            this.dgvTopScores.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopScores.Size = new System.Drawing.Size(466, 246);
            this.dgvTopScores.TabIndex = 0;
            // 
            // grpRecentChart
            // 
            this.grpRecentChart.Controls.Add(this.lblNoRecentData);
            this.grpRecentChart.Controls.Add(this.chartRecentScores);
            this.grpRecentChart.ForeColor = System.Drawing.Color.White;
            this.grpRecentChart.Location = new System.Drawing.Point(14, 318);
            this.grpRecentChart.Name = "grpRecentChart";
            this.grpRecentChart.Size = new System.Drawing.Size(472, 290);
            this.grpRecentChart.TabIndex = 5;
            this.grpRecentChart.TabStop = false;
            this.grpRecentChart.Text = "Son 10 Oyundaki Puanım (Çizgi Grafik)";
            // 
            // lblNoRecentData
            // 
            this.lblNoRecentData.BackColor = System.Drawing.Color.White;
            this.lblNoRecentData.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblNoRecentData.ForeColor = System.Drawing.Color.DimGray;
            this.lblNoRecentData.Location = new System.Drawing.Point(140, 130);
            this.lblNoRecentData.Name = "lblNoRecentData";
            this.lblNoRecentData.Size = new System.Drawing.Size(190, 32);
            this.lblNoRecentData.TabIndex = 1;
            this.lblNoRecentData.Text = "Henüz oyun yok";
            this.lblNoRecentData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoRecentData.Visible = false;
            // 
            // chartRecentScores
            // 
            chartArea1.Name = "MainArea";
            this.chartRecentScores.ChartAreas.Add(chartArea1);
            this.chartRecentScores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartRecentScores.Location = new System.Drawing.Point(3, 16);
            this.chartRecentScores.Name = "chartRecentScores";
            series1.ChartArea = "MainArea";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Name = "Puan";
            this.chartRecentScores.Series.Add(series1);
            this.chartRecentScores.Size = new System.Drawing.Size(466, 271);
            this.chartRecentScores.TabIndex = 0;
            // 
            // grpLevelChart
            // 
            this.grpLevelChart.Controls.Add(this.lblNoLevelData);
            this.grpLevelChart.Controls.Add(this.chartKillsByLevel);
            this.grpLevelChart.ForeColor = System.Drawing.Color.White;
            this.grpLevelChart.Location = new System.Drawing.Point(498, 318);
            this.grpLevelChart.Name = "grpLevelChart";
            this.grpLevelChart.Size = new System.Drawing.Size(472, 290);
            this.grpLevelChart.TabIndex = 6;
            this.grpLevelChart.TabStop = false;
            this.grpLevelChart.Text = "Level Bazında Toplam Öldürülen Zombi (Sütun Grafik)";
            // 
            // lblNoLevelData
            // 
            this.lblNoLevelData.BackColor = System.Drawing.Color.White;
            this.lblNoLevelData.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.lblNoLevelData.ForeColor = System.Drawing.Color.DimGray;
            this.lblNoLevelData.Location = new System.Drawing.Point(140, 130);
            this.lblNoLevelData.Name = "lblNoLevelData";
            this.lblNoLevelData.Size = new System.Drawing.Size(190, 32);
            this.lblNoLevelData.TabIndex = 1;
            this.lblNoLevelData.Text = "Henüz oyun yok";
            this.lblNoLevelData.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblNoLevelData.Visible = false;
            // 
            // chartKillsByLevel
            // 
            chartArea2.Name = "MainArea";
            this.chartKillsByLevel.ChartAreas.Add(chartArea2);
            this.chartKillsByLevel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartKillsByLevel.Location = new System.Drawing.Point(3, 16);
            this.chartKillsByLevel.Name = "chartKillsByLevel";
            series2.ChartArea = "MainArea";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            series2.Name = "Öldürülen";
            this.chartKillsByLevel.Series.Add(series2);
            this.chartKillsByLevel.Size = new System.Drawing.Size(466, 271);
            this.chartKillsByLevel.TabIndex = 0;
            // 
            // ScoreboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(38)))), ((int)(((byte)(34)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(984, 621);
            this.Controls.Add(this.grpLevelChart);
            this.Controls.Add(this.grpRecentChart);
            this.Controls.Add(this.grpTopScores);
            this.Controls.Add(this.grpUserScores);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.lblHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ScoreboardForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Skor Tablosu";
            this.Load += new System.EventHandler(this.ScoreboardForm_Load);
            this.grpUserScores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUserScores)).EndInit();
            this.grpTopScores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopScores)).EndInit();
            this.grpRecentChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartRecentScores)).EndInit();
            this.grpLevelChart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartKillsByLevel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpUserScores;
        private System.Windows.Forms.DataGridView dgvUserScores;
        private System.Windows.Forms.GroupBox grpTopScores;
        private System.Windows.Forms.DataGridView dgvTopScores;
        private System.Windows.Forms.GroupBox grpRecentChart;
        private System.Windows.Forms.Label lblNoRecentData;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartRecentScores;
        private System.Windows.Forms.GroupBox grpLevelChart;
        private System.Windows.Forms.Label lblNoLevelData;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartKillsByLevel;
    }
}
