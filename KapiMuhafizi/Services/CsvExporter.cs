using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using KapiMuhafizi.Data;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Services
{
    public static class CsvExporter
    {
        public const string HeaderLine = "Tarih;Level;Puan;Öldürülen;İçeri Geçen;Kapı Canı;Sonuç";

        public static void ExportToFile(string filePath, IEnumerable<GameResult> scores)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Dosya yolu boş olamaz.", "filePath");
            }

            var sb = new StringBuilder();
            sb.AppendLine(HeaderLine);

            if (scores != null)
            {
                foreach (GameResult item in scores)
                {
                    string dateText = item.PlayedAt.ToLocalTime()
                        .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    string outcomeText = item.Won ? "Kazandı" : "Kaybetti";

                    sb.Append(dateText).Append(';')
                      .Append(item.Level).Append(';')
                      .Append(item.Score).Append(';')
                      .Append(item.ZombiesKilled).Append(';')
                      .Append(item.ZombiesPassed).Append(';')
                      .Append(item.GateHpLeft).Append(';')
                      .AppendLine(outcomeText);
                }
            }

            // Excel'de Türkçe karakterler bozulmasın diye UTF-8 BOM ile yaz
            var utf8WithBom = new UTF8Encoding(true);
            File.WriteAllText(filePath, sb.ToString(), utf8WithBom);
        }

        public static void ExportUserScoresWithDialog(IWin32Window owner, User user)
        {
            if (user == null)
            {
                return;
            }

            List<GameResult> scores;
            try
            {
                scores = ScoreRepository.GetByUser(user.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(owner, "Skorlar okunurken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (scores.Count == 0)
            {
                MessageBox.Show(owner, "Dışa aktarılacak kayıtlı bir oyununuz bulunmuyor.",
                    "CSV'ye Aktar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Skorları CSV Olarak Kaydet";
                dialog.Filter = "CSV Dosyası (*.csv)|*.csv";
                dialog.DefaultExt = "csv";
                dialog.FileName = "skorlar_" + user.Username + ".csv";

                if (dialog.ShowDialog(owner) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    ExportToFile(dialog.FileName, scores);
                    MessageBox.Show(owner,
                        scores.Count + " oyun kaydı dışa aktarıldı:\n" + dialog.FileName,
                        "CSV'ye Aktar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(owner, "CSV dosyası yazılamadı:\n" + ex.Message,
                        "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
