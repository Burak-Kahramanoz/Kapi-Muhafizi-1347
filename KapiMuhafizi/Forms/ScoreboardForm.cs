using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using KapiMuhafizi.Data;
using KapiMuhafizi.Models;
using KapiMuhafizi.Services;

namespace KapiMuhafizi.Forms
{
    /// <summary>
    /// Kullanıcının skor geçmişini, genel en yüksek 10 skoru, çizgi/sütun grafiklerini ve CSV dışa aktarmayı sunar.
    /// </summary>
    public partial class ScoreboardForm : Form
    {
        private readonly User currentUser;

        // Designer için parametresiz kurucu: veritabanına erişmez.
        public ScoreboardForm()
        {
            InitializeComponent();
        }

        public ScoreboardForm(User user) : this()
        {
            currentUser = user;
            if (user != null)
            {
                Text = "Skor Tablosu - " + user.Username;
                lblHeader.Text = "Skor Tablosu — Muhafız: " + user.Username;
            }
        }

        private void ScoreboardForm_Load(object sender, EventArgs e)
        {
            if (DesignMode || currentUser == null)
            {
                return;
            }

            LoadScoreData();
        }

        private void LoadScoreData()
        {
            try
            {
                List<GameResult> userScores = ScoreRepository.GetByUser(currentUser.Id);
                List<GameResult> topScores = ScoreRepository.GetTopScores(10);
                List<GameResult> recentChronological = ScoreRepository.GetRecentByUserChronological(currentUser.Id, 10);
                int[] killsByLevel = ScoreRepository.GetTotalKillsByLevel(currentUser.Id);

                PopulateUserGrid(userScores);
                PopulateTopGrid(topScores);
                PopulateRecentScoresChart(recentChronological);
                PopulateKillsByLevelChart(killsByLevel, userScores.Count > 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Skor verileri yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateUserGrid(List<GameResult> scores)
        {
            var table = new DataTable();
            table.Columns.Add("Tarih", typeof(string));
            table.Columns.Add("Level", typeof(int));
            table.Columns.Add("Puan", typeof(int));
            table.Columns.Add("Öldürülen", typeof(int));
            table.Columns.Add("İçeri Geçen", typeof(int));
            table.Columns.Add("Kapı Canı", typeof(int));
            table.Columns.Add("Sonuç", typeof(string));

            foreach (GameResult item in scores)
            {
                table.Rows.Add(
                    item.PlayedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                    item.Level,
                    item.Score,
                    item.ZombiesKilled,
                    item.ZombiesPassed,
                    item.GateHpLeft,
                    item.Won ? "Kazandı" : "Kaybetti");
            }

            dgvUserScores.DataSource = table;
            if (dgvUserScores.Columns.Count >= 7)
            {
                dgvUserScores.Columns["Tarih"].FillWeight = 145f;
                dgvUserScores.Columns["Level"].FillWeight = 62f;
                dgvUserScores.Columns["Puan"].FillWeight = 75f;
            }
        }

        private void PopulateTopGrid(List<GameResult> topScores)
        {
            var table = new DataTable();
            table.Columns.Add("#", typeof(int));
            table.Columns.Add("Oyuncu", typeof(string));
            table.Columns.Add("Puan", typeof(int));
            table.Columns.Add("Level", typeof(int));
            table.Columns.Add("Öldürülen", typeof(int));
            table.Columns.Add("Sonuç", typeof(string));
            table.Columns.Add("Tarih", typeof(string));

            for (int i = 0; i < topScores.Count; i++)
            {
                GameResult item = topScores[i];
                table.Rows.Add(
                    i + 1,
                    item.Username,
                    item.Score,
                    item.Level,
                    item.ZombiesKilled,
                    item.Won ? "Kazandı" : "Kaybetti",
                    item.PlayedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture));
            }

            dgvTopScores.DataSource = table;
            if (dgvTopScores.Columns.Count >= 7)
            {
                dgvTopScores.Columns["#"].FillWeight = 42f;
                dgvTopScores.Columns["Level"].FillWeight = 62f;
                dgvTopScores.Columns["Tarih"].FillWeight = 145f;
            }
        }

        private void PopulateRecentScoresChart(List<GameResult> recentScores)
        {
            Series series = chartRecentScores.Series[0];
            series.Points.Clear();
            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.Color = Color.FromArgb(46, 125, 190);
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;
            series.IsValueShownAsLabel = true;

            ChartArea area = chartRecentScores.ChartAreas[0];
            area.AxisX.Title = "Oyun Sırası / Tarih";
            area.AxisY.Title = "Puan";
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.Minimum = 0;

            if (recentScores.Count == 0)
            {
                lblNoRecentData.Visible = true;
                lblNoRecentData.BringToFront();
                return;
            }

            lblNoRecentData.Visible = false;
            for (int i = 0; i < recentScores.Count; i++)
            {
                GameResult item = recentScores[i];
                string xLabel = (i + 1) + ". (" +
                    item.PlayedAt.ToLocalTime().ToString("HH:mm", CultureInfo.InvariantCulture) + ")";
                series.Points.AddXY(xLabel, item.Score);
            }
        }

        private void PopulateKillsByLevelChart(int[] killsByLevel, bool hasPlayedAnyGame)
        {
            Series series = chartKillsByLevel.Series[0];
            series.Points.Clear();
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;

            ChartArea area = chartKillsByLevel.ChartAreas[0];
            area.AxisX.Title = "Seviye";
            area.AxisY.Title = "Toplam Öldürülen Zombi";
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.Minimum = 0;

            if (!hasPlayedAnyGame)
            {
                lblNoLevelData.Visible = true;
                lblNoLevelData.BringToFront();
                return;
            }

            lblNoLevelData.Visible = false;
            int p1 = series.Points.AddXY("Level 1\nKöy Girişi", killsByLevel[0]);
            int p2 = series.Points.AddXY("Level 2\nOrman Yolu", killsByLevel[1]);
            int p3 = series.Points.AddXY("Level 3\nKale Kapısı", killsByLevel[2]);

            series.Points[p1].Color = Color.FromArgb(76, 165, 88);
            series.Points[p2].Color = Color.FromArgb(228, 152, 52);
            series.Points[p3].Color = Color.FromArgb(196, 68, 58);
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            CsvExporter.ExportUserScoresWithDialog(this, currentUser);
        }
    }
}
