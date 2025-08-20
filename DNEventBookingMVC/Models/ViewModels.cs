using Microsoft.Build.Framework;

namespace DNEventBookingMVC.Models
{
    public class LoginViewModel
    {
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class AuthResponse
    {
        public string Token { get; set; }
        public string Expiration { get; set; }
    }
}
