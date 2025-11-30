using System.ComponentModel.DataAnnotations;

namespace back.Domain
{
    public class LoginRequest // Класс, ответственный за данные, которые к нам приходят
    {
        [Required]
        // Требование к длине login
        [MaxLength(100)]
        [MinLength(1)] 
        public string Login { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
