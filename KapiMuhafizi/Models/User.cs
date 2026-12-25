using System;

namespace KapiMuhafizi.Models
{
    /// <summary>
    /// Giriş yapmış kullanıcıyı temsil eder. Şifre bilgisi bu nesnede tutulmaz.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
