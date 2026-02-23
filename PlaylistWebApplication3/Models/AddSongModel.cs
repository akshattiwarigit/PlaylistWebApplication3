using Microsoft.Build.Framework;

namespace PlaylistWebApplication3.Models
{
    public class AddSongModel
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Artist { get; set; }
    }
}
