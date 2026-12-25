using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using KapiMuhafizi.Models;

namespace KapiMuhafizi.Data
{
    /// <summary>
    /// Scores tablosu işlemleri. Tüm sorgular parametreli, bağlantılar using bloğu içindedir.
    /// </summary>
    public static class ScoreRepository
    {
        /// <summary>Tamamlanmış bir oyunun sonucunu tek satır olarak kaydeder.</summary>
        public static void Save(GameResult result)
        {
            if (result == null)
            {
                throw new ArgumentNullException("result");
            }

            string playedAtUtc = result.PlayedAt.ToUniversalTime()
                .ToString("o", CultureInfo.InvariantCulture);

            const string sql = @"
INSERT INTO Scores
    (UserId, Score, Level, ZombiesKilled, Level1Kills, Level2Kills, Level3Kills,
     ZombiesPassed, GateHpLeft, Won, PlayedAt)
VALUES
    (@userId, @score, @level, @zombiesKilled, @l1, @l2, @l3,
     @passed, @gateHp, @won, @playedAt);";

            using (SQLiteConnection connection = DatabaseHelper.OpenConnection())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", result.UserId);
                command.Parameters.AddWithValue("@score", result.Score);
                command.Parameters.AddWithValue("@level", result.Level);
                command.Parameters.AddWithValue("@zombiesKilled", result.ZombiesKilled);
                command.Parameters.AddWithValue("@l1", result.Level1Kills);
                command.Parameters.AddWithValue("@l2", result.Level2Kills);
                command.Parameters.AddWithValue("@l3", result.Level3Kills);
                command.Parameters.AddWithValue("@passed", result.ZombiesPassed);
                command.Parameters.AddWithValue("@gateHp", result.GateHpLeft);
                command.Parameters.AddWithValue("@won", result.Won ? 1 : 0);
                command.Parameters.AddWithValue("@playedAt", playedAtUtc);
                command.ExecuteNonQuery();
            }
        }

        /// <summary>Kullanıcının tüm oyun kayıtlarını yeniden eskiye doğru döndürür.</summary>
        public static List<GameResult> GetByUser(int userId)
        {
            const string sql = @"
SELECT s.Id, s.UserId, u.Username, s.Score, s.Level,
       s.Level1Kills, s.Level2Kills, s.Level3Kills,
       s.ZombiesPassed, s.GateHpLeft, s.Won, s.PlayedAt
FROM Scores s
INNER JOIN Users u ON u.Id = s.UserId
WHERE s.UserId = @userId
ORDER BY s.PlayedAt DESC, s.Id DESC;";

            var results = new List<GameResult>();
            using (SQLiteConnection connection = DatabaseHelper.OpenConnection())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(ReadGameResult(reader));
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// Çizgi grafik için kullanıcının son N oyununu alır (ORDER BY PlayedAt DESC, Id DESC LIMIT N)
        /// ve eskiden yeniye doğru sıralı döndürür.
        /// </summary>
        public static List<GameResult> GetRecentByUserChronological(int userId, int limit = 10)
        {
            const string sql = @"
SELECT s.Id, s.UserId, u.Username, s.Score, s.Level,
       s.Level1Kills, s.Level2Kills, s.Level3Kills,
       s.ZombiesPassed, s.GateHpLeft, s.Won, s.PlayedAt
FROM Scores s
INNER JOIN Users u ON u.Id = s.UserId
WHERE s.UserId = @userId
ORDER BY s.PlayedAt DESC, s.Id DESC
LIMIT @limit;";

            var results = new List<GameResult>();
            using (SQLiteConnection connection = DatabaseHelper.OpenConnection())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                command.Parameters.AddWithValue("@limit", limit);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(ReadGameResult(reader));
                    }
                }
            }

            // Grafikte eskiden yeniye göstermek için ters çevir
            results.Reverse();
            return results;
        }

        /// <summary>Tüm kullanıcılar genelinde en yüksek puanlı ilk N oyunu döndürür.</summary>
        public static List<GameResult> GetTopScores(int limit = 10)
        {
            const string sql = @"
SELECT s.Id, s.UserId, u.Username, s.Score, s.Level,
       s.Level1Kills, s.Level2Kills, s.Level3Kills,
       s.ZombiesPassed, s.GateHpLeft, s.Won, s.PlayedAt
FROM Scores s
INNER JOIN Users u ON u.Id = s.UserId
ORDER BY s.Score DESC, s.PlayedAt ASC, s.Id ASC
LIMIT @limit;";

            var results = new List<GameResult>();
            using (SQLiteConnection connection = DatabaseHelper.OpenConnection())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@limit", limit);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        results.Add(ReadGameResult(reader));
                    }
                }
            }
            return results;
        }

        /// <summary>
        /// Sütun grafik için kullanıcının tüm oyunlarındaki seviye bazlı öldürme toplamlarını döndürür.
        /// Dönen dizi 3 elemanlıdır: [Level1Toplam, Level2Toplam, Level3Toplam].
        /// </summary>
        public static int[] GetTotalKillsByLevel(int userId)
        {
            const string sql = @"
SELECT COALESCE(SUM(Level1Kills), 0) AS L1,
       COALESCE(SUM(Level2Kills), 0) AS L2,
       COALESCE(SUM(Level3Kills), 0) AS L3
FROM Scores
WHERE UserId = @userId;";

            using (SQLiteConnection connection = DatabaseHelper.OpenConnection())
            using (var command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new[]
                        {
                            Convert.ToInt32(reader["L1"]),
                            Convert.ToInt32(reader["L2"]),
                            Convert.ToInt32(reader["L3"])
                        };
                    }
                }
            }

            return new[] { 0, 0, 0 };
        }

        private static GameResult ReadGameResult(SQLiteDataReader reader)
        {
            DateTime playedAt;
            string rawDate = Convert.ToString(reader["PlayedAt"]);
            if (!DateTime.TryParse(rawDate, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out playedAt))
            {
                playedAt = DateTime.UtcNow;
            }

            return new GameResult
            {
                Id = Convert.ToInt32(reader["Id"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Username = Convert.ToString(reader["Username"]),
                Score = Convert.ToInt32(reader["Score"]),
                Level = Convert.ToInt32(reader["Level"]),
                Level1Kills = Convert.ToInt32(reader["Level1Kills"]),
                Level2Kills = Convert.ToInt32(reader["Level2Kills"]),
                Level3Kills = Convert.ToInt32(reader["Level3Kills"]),
                ZombiesPassed = Convert.ToInt32(reader["ZombiesPassed"]),
                GateHpLeft = Convert.ToInt32(reader["GateHpLeft"]),
                Won = Convert.ToInt32(reader["Won"]) != 0,
                PlayedAt = playedAt
            };
        }
    }
}
