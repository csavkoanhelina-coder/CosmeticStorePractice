using System;
using System.Collections.Generic;
using System.Text;

namespace CosmeticStorePractice
{
    /// <summary>
    /// Описує користувача системи.
    /// Використовується для авторизації та визначення ролі.
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
