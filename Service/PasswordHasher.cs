using BCrypt.Net;

namespace back.Service
{
    public static class PasswordHasher // Сервис для хеширования паролей
    {
        public static string HashPassword(string password) // метод для хеширования пароля
        {
            return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12); // workFactor - сложность вычисления для хеширования пароля
        }
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
        }
    }
}