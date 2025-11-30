using back.Domain;
using back.Repository;
using System.Security.Cryptography.X509Certificates;

namespace back.Service
{
    public interface IAuthService
    {
        Task<string?> Authenticate(LoginRequest request);
        Task<bool> Register(LoginRequest request);
    }
    public class AuthService : IAuthService
    {
        private readonly IUserRepo _userRepo; // Создаём репозиторий
        private readonly IJwtService _jwtService; // Сервис для выдачи токенов авторизации
        public AuthService(IUserRepo userRepo, IJwtService jwtService)
        {
            _userRepo = userRepo;
            _jwtService = jwtService;
        }
        public async Task<string?> Authenticate(LoginRequest request)
        {
            try
            {
                var user = await _userRepo.GetUser(request.Login);
                if (user == null || !PasswordHasher.VerifyPassword(request.Password, user.Password)) // нет user или пароли не совпадают
                {
                    return null;
                }
                return _jwtService.GenerateToken(user); // создаём и возвращаем токен авторизации
            }
            catch
            {
                return null;
            }
        }
        public async Task<bool> Register(LoginRequest request)
        {
            try
            {
                var hashedPass = PasswordHasher.HashPassword(request.Password); // Создаём хешированный пароль
                var user = await _userRepo.AddUser(request.Login, hashedPass);
                if (user == null)
                {
                    return false;
                }
                return true;
            }
            catch
            {
                return false;
            }

        }
    }
}    

