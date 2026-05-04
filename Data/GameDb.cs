using Microsoft.EntityFrameworkCore;
using GameServer.Entities;

namespace GameServer.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\User\source\repos\Server\Games.mdf;Integrated Security=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>().HasData(
                new Game { Id = 1, Name = "Witcher 3", Description = "RPG від CD Projekt", Price = 299, YearOfRelease = 2015, PictureFilePath = "witcher3.jpg" },
                new Game { Id = 2, Name = "Cyberpunk 2077", Description = "Sci-Fi RPG", Price = 499, YearOfRelease = 2020, PictureFilePath = "cyberpunk.jpg" },
                new Game { Id = 3, Name = "Minecraft", Description = "Sandbox гра", Price = 199, YearOfRelease = 2011, PictureFilePath = "minecraft.jpg" },

                new Game { Id = 4, Name = "GTA V", Description = "Open world екшн", Price = 349, YearOfRelease = 2013, PictureFilePath = "gtav.jpg" },
                new Game { Id = 5, Name = "Red Dead Redemption 2", Description = "Вестерн екшн", Price = 399, YearOfRelease = 2018, PictureFilePath = "rdr2.jpg" },
                new Game { Id = 6, Name = "Assassin's Creed Valhalla", Description = "Екшн про вікінгів", Price = 459, YearOfRelease = 2020, PictureFilePath = "ac_valhalla.jpg" },
                new Game { Id = 7, Name = "Far Cry 5", Description = "Шутер від першої особи", Price = 299, YearOfRelease = 2018, PictureFilePath = "farcry5.jpg" },
                new Game { Id = 8, Name = "Call of Duty: Warzone", Description = "Battle Royale шутер", Price = 0, YearOfRelease = 2020, PictureFilePath = "warzone.jpg" },
                new Game { Id = 9, Name = "Dota 2", Description = "MOBA гра", Price = 0, YearOfRelease = 2013, PictureFilePath = "dota2.jpg" },
                new Game { Id = 10, Name = "CS:GO", Description = "Онлайн шутер", Price = 0, YearOfRelease = 2012, PictureFilePath = "csgo.jpg" }
                
            );
        }
    }
}