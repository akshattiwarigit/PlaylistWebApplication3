using Microsoft.EntityFrameworkCore;

namespace PlaylistWebApplication3.Models
{
    public class AppDb: DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=PRINCE-PC;initial catalog=db_playlistWebApplication;Integrated security=true;trustservercertificate=true");
        }
        public DbSet<Register> registerModels { get; set; }
        public DbSet<UsersModel> Users { get; set; }
        public DbSet<AddSongModel> AddSong { get; set; }
        public DbSet<FavoriteModel> FavoriteSongs { get; set; }
        



    }
}
