using System;
using System.Data.SQLite;
using System.IO;

namespace KapiMuhafizi.Data
{
    public static class DatabaseHelper
    {
        public const string DatabaseFileName = "kapimuhafizi.db";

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

        // İlk açılışta veritabanı dosyasını ve tabloları hazırlar
        public static void Initialize()
        {
            using (SQLiteConnection connection = OpenConnection())
            {
            }
        }

        // Bağlantıyı açar; dosya silinmişse tabloları yeniden oluşturur
        public static SQLiteConnection OpenConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + DatabasePath + ";Version=3;");
            connection.Open();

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
