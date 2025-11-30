using back.Repository;
using back.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace back
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Регистрируем настройки (контекст БД) для работы с БД (DefaultConnection - строка подключения к БД из файла appsettings.json)
            builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
            // Регистрируем настройки токена 
            builder.Services.AddScoped<IJwtService, JwtService>();
            builder.Services.AddScoped<IUserRepo, UserRepo>();  // Регистрируем репозиторий
            builder.Services.AddScoped<IAuthService, AuthService>(); // Регистрируем сервис авторизации из файла AuthService

            // Чтобы из браузера достучаться до api, создаём свою политику AllowAll
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyHeader() // Допустимы любые заголовки
                           .AllowAnyOrigin() // Подключиться может любой
                           .AllowAnyMethod(); // Допустимы любые методы (post, fetch, get)

                });
            });

            // Настройка аутентификации
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; // По умолчанию настройк ааутентификации Jwt
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }) // Настройки JwtBearer
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    { // Параметры валидации токена
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!))
                    };
                });

            builder.Services.AddAuthorization();
            builder.Services.AddControllers();            
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
                        
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowALL"); // Используем созданную выше политику

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}