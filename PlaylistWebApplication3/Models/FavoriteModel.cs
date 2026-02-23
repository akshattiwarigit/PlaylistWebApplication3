using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Build.Framework;

namespace PlaylistWebApplication3.Models
{
    public class FavoriteModel
    {
        public int Id { get; set; }

        [ValidateNever]
        public string AddedBy { get; set; }

        [Required]
        public string SongName { get; set; }

        [Required]
        public string ArtistName { get; set; }

       
    }
}
