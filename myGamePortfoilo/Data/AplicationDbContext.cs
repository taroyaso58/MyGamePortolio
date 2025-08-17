using Microsoft.EntityFrameworkCore;
using MyGamePortfolio.Models;
using System.Security.Cryptography;
using System.Text;

namespace MyGamePortfolio.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Game> Games { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<GameScore> GameScores { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Game configuration
            modelBuilder.Entity<Game>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(2000);
                entity.Property(e => e.ShortDescription).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
                entity.Property(e => e.GameUrl).HasMaxLength(500);
                entity.Property(e => e.GitHubUrl).HasMaxLength(500);
                entity.Property(e => e.TechnologiesJson).HasMaxLength(1000);
                entity.Property(e => e.ScreenshotsJson).HasMaxLength(2000);
                
                entity.HasIndex(e => e.Category);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.IsActive);
            });

            // User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FirstName).HasMaxLength(100);
                entity.Property(e => e.LastName).HasMaxLength(100);
                
                entity.HasIndex(e => e.Username).IsUnique();
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // GameScore configuration
            modelBuilder.Entity<GameScore>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Notes).HasMaxLength(500);
                
                entity.HasOne(d => d.Game)
                    .WithMany(p => p.GameScores)
                    .HasForeignKey(d => d.GameId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.GameScores)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.GameId, e.UserId, e.PlayedDate });
            });

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Create admin user
            var adminPasswordHash = HashPassword("admin123");
            var adminUser = new User
            {
                Id = 1,
                Username = "admin",
                Email = "admin@mygameportfolio.com",
                PasswordHash = adminPasswordHash,
                FirstName = "Admin",
                LastName = "User",
                Role = UserRole.Admin,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            // Create test user
            var testPasswordHash = HashPassword("test123");
            var testUser = new User
            {
                Id = 2,
                Username = "testuser",
                Email = "test@mygameportfolio.com",
                PasswordHash = testPasswordHash,
                FirstName = "Test",
                LastName = "User",
                Role = UserRole.User,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            modelBuilder.Entity<User>().HasData(adminUser, testUser);

            // Seed games
            var games = new[]
            {
                new Game
                {
                    Id = 1,
                    Title = "Space Adventure",
                    ShortDescription = "Uzayda geçen aksiyon dolu bir macera oyunu",
                    Description = "Uzayın derinliklerinde düşmanlarla savaşırken kaynaklarını yönet ve galaksiyi keşfet. Bu oyun Unity motoru kullanılarak geliştirilmiş olup, 3D grafikleri ve etkileyici ses efektleri ile oyuncuları uzayın derinliklerine götürüyor.",
                    ImageUrl = "/images/games/space-adventure.jpg",
                    GameUrl = "https://example.com/space-adventure",
                    GitHubUrl = "https://github.com/yourname/space-adventure",
                    TechnologiesJson = "[\"Unity\", \"C#\", \"Blender\"]",
                    ScreenshotsJson = "[\"/images/games/space1.jpg\", \"/images/games/space2.jpg\", \"/images/games/space3.jpg\"]",
                    CreatedDate = DateTime.UtcNow.AddMonths(-6),
                    Category = "Action",
                    Status = GameStatus.Completed,
                    IsActive = true,
                    PlayCount = 150
                },
                new Game
                {
                    Id = 2,
                    Title = "Puzzle Master",
                    ShortDescription = "Zeka oyunu severlere özel bulmaca koleksiyonu",
                    Description = "Farklı zorluk seviyelerinde 100'den fazla bulmaca ile beyninizi çalıştırın. Web tabanlı bu oyun HTML5 Canvas kullanılarak geliştirilmiş ve tüm cihazlarda sorunsuz çalışmaktadır.",
                    ImageUrl = "/images/games/puzzle-master.jpg",
                    GitHubUrl = "https://github.com/yourname/puzzle-master",
                    TechnologiesJson = "[\"HTML5\", \"JavaScript\", \"CSS3\", \"Canvas API\"]",
                    ScreenshotsJson = "[\"/images/games/puzzle1.jpg\", \"/images/games/puzzle2.jpg\"]",
                    CreatedDate = DateTime.UtcNow.AddMonths(-3),
                    Category = "Puzzle",
                    Status = GameStatus.InDevelopment,
                    IsActive = true,
                    PlayCount = 89
                },
                new Game
                {
                    Id = 3,
                    Title = "Racing Fever",
                    ShortDescription = "Hızlı ve rekabetçi araba yarışı oyunu",
                    Description = "Farklı pistlerde, çeşitli arabalarla yarış. Arkadaşlarınla rekabet et! Unreal Engine 5 kullanılarak geliştirilmiş bu oyun, gerçekçi fizik motoru ve muhteşem grafikler sunuyor.",
                    ImageUrl = "/images/games/racing-fever.jpg",
                    TechnologiesJson = "[\"Unreal Engine 5\", \"C++\", \"Blueprint\"]",
                    ScreenshotsJson = "[\"/images/games/racing1.jpg\", \"/images/games/racing2.jpg\", \"/images/games/racing3.jpg\"]",
                    CreatedDate = DateTime.UtcNow.AddMonths(-1),
                    Category = "Racing",
                    Status = GameStatus.Prototype,
                    IsActive = true,
                    PlayCount = 45
                },
                new Game
                {
                    Id = 4,
                    Title = "Tower Defense Pro",
                    ShortDescription = "Stratejik kule savunma oyunu",
                    Description = "Düşman dalgalarına karşı kulelerini stratejik olarak yerleştir ve üssünü savun.",
                    ImageUrl = "/images/games/tower-defense.jpg",
                    TechnologiesJson = "[\"Godot\", \"GDScript\", \"Aseprite\"]",
                    ScreenshotsJson = "[\"/images/games/tower1.jpg\", \"/images/games/tower2.jpg\"]",
                    CreatedDate = DateTime.UtcNow.AddMonths(-4),
                    Category = "Strategy",
                    Status = GameStatus.Completed,
                    IsActive = true,
                    PlayCount = 234
                }
            };

            modelBuilder.Entity<Game>().HasData(games);
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "MyGamePortfolio_Salt"));
            return Convert.ToBase64String(hashedBytes);
        }
    }
}