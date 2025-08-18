using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Model
{
    public class TokenRequest
    {
        [Required, MaxLength(50)]
        public string Email { get; set; }
        [Required, MaxLength(50)]
        public string Password { get; set; }

    }
}
