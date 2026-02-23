using System.ComponentModel.DataAnnotations;

namespace PlaylistWebApplication3.Models
{
    public class Register
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "User Name is required")]
        
        public string Username { get; set; }

        [Required(ErrorMessage = "Email is required")]
        
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required")]
        
        public string Password { get; set; }

        [Required(ErrorMessage = "Date of Birth is required")]
        
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Please select your gender")]
        public string Gender { get; set; }

        // Date when the user joined the Playlist app
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
