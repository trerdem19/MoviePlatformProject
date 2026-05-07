using Microsoft.EntityFrameworkCore;
namespace MoviePlatformProject.Models {
    public class AppDbContext : DbContext {
        public AppDbContext() { }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
            if (!optionsBuilder.IsConfigured) {
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MoviePlatformDb;Trusted_Connection=True;MultipleActiveResultSets=true");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            // Veritabanı oluşurken eklenecek varsayılan filmler
            modelBuilder.Entity<Movie>().HasData(
                new Movie { Id = 1, Title = "Inception", Category = "Bilim Kurgu", Description = "Rüya içinde rüya... Zihnin sınırlarını zorlayan bir macera.", ImageUrl = "https://images.unsplash.com/photo-1440404653325-ab127d49abc1?auto=format&fit=crop&w=400&q=80" },
                new Movie { Id = 2, Title = "The Dark Knight", Category = "Aksiyon", Description = "Gotham'ın koruyucusu Joker'e karşı amansız bir mücadelede.", ImageUrl = "https://images.unsplash.com/photo-1509347528160-9a9e33742cdb?auto=format&fit=crop&w=400&q=80" },
                new Movie { Id = 3, Title = "Interstellar", Category = "Uzay / Drama", Description = "İnsanlığın kurtuluşu için galaksiler arası bir yolculuk.", ImageUrl = "https://images.unsplash.com/photo-1462331940025-496dfbfc7564?auto=format&fit=crop&w=400&q=80" }
            );
        }
    }
}
