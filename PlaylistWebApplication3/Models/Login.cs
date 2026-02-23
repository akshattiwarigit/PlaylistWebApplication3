using System.ComponentModel.DataAnnotations;

namespace PlaylistWebApplication3.Models
{
    public class Login
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }


    }
}
