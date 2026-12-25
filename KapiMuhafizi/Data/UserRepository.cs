using System;
using System.Data.SQLite;
using System.Globalization;
using KapiMuhafizi.Models;
using KapiMuhafizi.Services;

namespace KapiMuhafizi.Data
{
    /// <summary>
    /// Users tablosu işlemleri. Tüm sorgular parametrelidir.
    /// </summary>
    public static class UserRepository
    {
        /// <summary>Kullanıcı adı daha önce alınmış mı? (Büyük/küçük harf duyarsız)</summary>
        public static bool UsernameExists(string username)
        {
            using (SQLiteConnection connection = DatabaseHelper.OpenConnection())
            using (var command = new SQLiteCommand(
                "SELECT COUNT(*) FROM Users WHERE Username = @username COLLATE NOCASE;", connection))
            {
                command.Parameters.AddWithValue("@username", username);
                long count = (long)command.ExecuteScalar();
                return count > 0;
            }
        }

        /// <summary>
        /// Yeni kullanıcı kaydeder. Kullanıcı adı alınmışsa false döner.
        /// </summary>
        public static bool Register(string username, string password)
        {
            if (UsernameExists(username))
            {
                return false;
            }

            string salt = PasswordHasher.CreateSalt();
            string hash = PasswordHasher.HashPassword(password, salt);
            string createdAt = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);

            using (SQLiteConnection connection = DatabaseHelper.OpenConnection())
            using (var command = new SQLiteCommand(
                "INSERT INTO Users (Username, PasswordHash, Salt, CreatedAt) VALUES (@username, @hash, @salt, @createdAt);",
                connection))
            {
                command.Parameters.AddWithValue("@username", username);
                command.Parameters.AddWithValue("@hash", hash);
                command.Parameters.AddWithValue("@salt", salt);
                command.Parameters.AddWithValue("@createdAt", createdAt);
                command.ExecuteNonQuery();
            }
            return true;
        }

        /// <summary>
        /// Kullanıcı adı ve şifre doğruysa User nesnesi, değilse null döner.
        /// </summary>
        public static User Login(string username, string password)
        {
            int id;
            string storedName, hash, salt, createdAt;

            using (SQLiteConnection connection = DatabaseHelper.OpenConnection())
            using (var command = new SQLiteCommand(
                "SELECT Id, Username, PasswordHash, Salt, CreatedAt FROM Users WHERE Username = @username COLLATE NOCASE;",
                connection))
            {
                command.Parameters.AddWithValue("@username", username);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    id = Convert.ToInt32(reader["Id"]);
                    storedName = Convert.ToString(reader["Username"]);
                    hash = Convert.ToString(reader["PasswordHash"]);
                    salt = Convert.ToString(reader["Salt"]);
                    createdAt = Convert.ToString(reader["CreatedAt"]);
                }
            }

            if (!PasswordHasher.VerifyPassword(password, salt, hash))
            {
                return null;
            }

            DateTime created;
            DateTime.TryParse(createdAt, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out created);

            return new User { Id = id, Username = storedName, CreatedAt = created };
        }
    }
}
