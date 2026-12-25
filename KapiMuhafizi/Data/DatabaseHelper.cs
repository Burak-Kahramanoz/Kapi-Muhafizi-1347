using System;
using System.Data.SQLite;
using System.IO;

namespace KapiMuhafizi.Data
{
    /// <summary>
    /// SQLite bağlantısını açar ve tabloları oluşturur.
    /// Veritabanı dosyası uygulama klasöründe "kapimuhafizi.db" adıyla durur.
    /// </summary>
    public static class DatabaseHelper
    {
        public const string DatabaseFileName = "kapimuhafizi.db";

        // Tablolar yoksa oluşturulur (IF NOT EXISTS), varsa dokunulmaz.
        private const string CreateTablesSql = @"
CREATE TABLE IF NOT EXISTS Users (
    Id           INTEGER PRIMARY KEY AUTOINCREMENT,
    Username     TEXT NOT NULL UNIQUE,
    PasswordHash TEXT NOT NULL,
    Salt         TEXT NOT NULL,
    CreatedAt    TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Scores (
    Id             INTEGER PRIMARY KEY AUTOINCREMENT,
    UserId         INTEGER NOT NULL,
    Score          INTEGER NOT NULL,
    Level          INTEGER NOT NULL,
    ZombiesKilled  INTEGER NOT NULL,
    Level1Kills    INTEGER NOT NULL DEFAULT 0 CHECK (Level1Kills >= 0),
    Level2Kills    INTEGER NOT NULL DEFAULT 0 CHECK (Level2Kills >= 0),
    Level3Kills    INTEGER NOT NULL DEFAULT 0 CHECK (Level3Kills >= 0),
    ZombiesPassed  INTEGER NOT NULL,
    GateHpLeft     INTEGER NOT NULL,
    Won            INTEGER NOT NULL,
    PlayedAt       TEXT NOT NULL,
    CHECK (ZombiesKilled = Level1Kills + Level2Kills + Level3Kills),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);";

        public static string DatabasePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DatabaseFileName); }
        }

        /// <summary>
        /// Uygulama açılırken çağrılır: dosya yoksa oluşturur, tabloları hazırlar.
        /// </summary>
        public static void Initialize()
        {
            using (SQLiteConnection connection = OpenConnection())
            {
                // OpenConnection tabloları zaten hazırlıyor; burada ek iş yok.
            }
        }

        /// <summary>
        /// Açık bir bağlantı döndürür. Çağıran taraf bağlantıyı "using" ile kapatmalıdır.
        /// Dosya çalışma sırasında silinse bile tablolar yeniden oluşturulur.
        /// </summary>
        public static SQLiteConnection OpenConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + DatabasePath + ";Version=3;");
            connection.Open();

            // Her bağlantıda yabancı anahtar denetimini aç.
            using (var pragma = new SQLiteCommand("PRAGMA foreign_keys = ON;", connection))
            {
                pragma.ExecuteNonQuery();
            }

            using (var create = new SQLiteCommand(CreateTablesSql, connection))
            {
                create.ExecuteNonQuery();
            }

            return connection;
        }
    }
}
