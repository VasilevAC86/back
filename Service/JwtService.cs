using back.Domain;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace back.Service
{
    public interface IJwtService // Интерфейс, по которому будет работать класс
    {         
        string GenerateToken(User user); // Существует ли токен

        int? ValidateToken(string token); // Правильный ли токен (не устарел ли)
    } 
    public class JwtService: IJwtService // Взаимодействие с jwt-токенами
    {
        private readonly IConfiguration _configuration; // для хранения ключа токена из файла appsettings.json

        public JwtService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GenerateToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256); // Алгоритм шифрования
            var claims = new[] // массив клеймов (то, что мы будем хранить в токене - id пользователя и пр.)
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Login),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // уникальный идентификатор токена
            };
            var token = new JwtSecurityToken( // создаём сам токен
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpiryMinutes"])),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token); // Создаём токен и возвращаем его строковое значание
        }

        public int? ValidateToken(string token)
        {            
            if (string.IsNullOrEmpty(token)) // Не пустой ли токен
            {
                return null;
            }
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"]!);
            try // пробуем свалидировать токен
            {
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken); // out - это ссылка на выход
                var jwtToken = (JwtSecurityToken)validatedToken;
                return int.Parse(jwtToken.Claims.First(x => x.Type == ClaimTypes.NameIdentifier).Value); // NameIdentifier - это и есть id
            }
            catch
            {
                return null;
            }
        }
    }
}
