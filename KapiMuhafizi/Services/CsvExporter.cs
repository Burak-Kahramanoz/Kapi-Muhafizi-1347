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
    /// <summary>
    /// Kullanıcının skor geçmişini Excel uyumlu, noktalı virgül ayraçlı ve UTF-8 BOM'lu CSV olarak dışa aktarır.
    /// </summary>
    public static class CsvExporter
    {
        public const string HeaderLine = "Tarih;Level;Puan;Öldürülen;İçeri Geçen;Kapı Canı;Sonuç";

        /// <summary>Verilen skor listesini belirtilen dosya yoluna UTF-8 (BOM'lu) CSV olarak yazar.</summary>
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

            // Türkçe karakterlerin Excel'de bozulmaması için UTF-8 BOM (true) kullanılır
            var utf8WithBom = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
            File.WriteAllText(filePath, sb.ToString(), utf8WithBom);
        }

        /// <summary>
        /// SaveFileDialog açarak aktif kullanıcının tüm skorlarını CSV dosyasına kaydeder.
        /// </summary>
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
                        scores.Count + " oyun kaydı başarıyla dışa aktarıldı:\n" + dialog.FileName,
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
