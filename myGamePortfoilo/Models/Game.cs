using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyGamePortfolio.Models
{
    public class Game
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [StringLength(2000)]
        public string Description { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string ShortDescription { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string ImageUrl { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? GameUrl { get; set; }
        
        [StringLength(500)]
        public string? GitHubUrl { get; set; }
        
        [StringLength(1000)]
        public string TechnologiesJson { get; set; } = "[]";
        
        [StringLength(2000)]
        public string ScreenshotsJson { get; set; } = "[]";
        
        public DateTime CreatedDate { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Category { get; set; } = string.Empty;
        
        public GameStatus Status { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        public int PlayCount { get; set; } = 0;
        
        // Navigation properties
        public virtual ICollection<GameScore> GameScores { get; set; } = new List<GameScore>();
        
        // Helper properties (not mapped)
        [NotMapped]
        public List<string> Technologies 
        { 
            get => string.IsNullOrEmpty(TechnologiesJson) ? new List<string>() : 
                   System.Text.Json.JsonSerializer.Deserialize<List<string>>(TechnologiesJson) ?? new List<string>();
            set => TechnologiesJson = System.Text.Json.JsonSerializer.Serialize(value);
        }
        
        [NotMapped]
        public List<string> Screenshots 
        { 
            get => string.IsNullOrEmpty(ScreenshotsJson) ? new List<string>() : 
                   System.Text.Json.JsonSerializer.Deserialize<List<string>>(ScreenshotsJson) ?? new List<string>();
            set => ScreenshotsJson = System.Text.Json.JsonSerializer.Serialize(value);
        }
    }

    public enum GameStatus
    {
        InDevelopment,
        Completed,
        OnHold,
        Prototype
    }

    public class User
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        [StringLength(255)]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;
        
        public UserRole Role { get; set; } = UserRole.User;
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime? LastLoginDate { get; set; }
        
        public bool IsActive { get; set; } = true;
        
        // Navigation properties
        public virtual ICollection<GameScore> GameScores { get; set; } = new List<GameScore>();
        
        [NotMapped]
        public string FullName => $"{FirstName} {LastName}".Trim();
    }

    public enum UserRole
    {
        User,
        Admin
    }

    public class GameScore
    {
        public int Id { get; set; }
        
        [Required]
        public int GameId { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        public int Score { get; set; }
        
        public int Level { get; set; } = 1;
        
        public TimeSpan PlayTime { get; set; }
        
        public DateTime PlayedDate { get; set; } = DateTime.UtcNow;
        
        [StringLength(500)]
        public string? Notes { get; set; }
        
        // Navigation properties
        public virtual Game Game { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }

    // ViewModels
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;
        
        [Display(Name = "Beni Hatırla")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required]
        [StringLength(100)]
        [Display(Name = "Kullanıcı Adı")]
        public string Username { get; set; } = string.Empty;
        
        [Required]
        [EmailAddress]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100)]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(100, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Şifre")]
        public string Password { get; set; } = string.Empty;
        
        [DataType(DataType.Password)]
        [Display(Name = "Şifre Tekrar")]
        [Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class GameCreateEditViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [Display(Name = "Oyun Adı")]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Kısa Açıklama")]
        public string ShortDescription { get; set; } = string.Empty;
        
        [Required]
        [Display(Name = "Detaylı Açıklama")]
        public string Description { get; set; } = string.Empty;
        
        [Display(Name = "Kapak Resmi URL")]
        public string ImageUrl { get; set; } = string.Empty;
        
        [Display(Name = "Oyun URL")]
        public string? GameUrl { get; set; }
        
        [Display(Name = "GitHub URL")]
        public string? GitHubUrl { get; set; }
        
        [Required]
        [Display(Name = "Kategori")]
        public string Category { get; set; } = string.Empty;
        
        [Display(Name = "Durum")]
        public GameStatus Status { get; set; }
        
        [Display(Name = "Teknolojiler (virgülle ayırın)")]
        public string TechnologiesString { get; set; } = string.Empty;
        
        [Display(Name = "Ekran Görüntüleri (virgülle ayırın)")]
        public string ScreenshotsString { get; set; } = string.Empty;
        
        [Display(Name = "Aktif")]
        public bool IsActive { get; set; } = true;
    }

    public class GameScoreViewModel
    {
        public int GameId { get; set; }
        public string GameTitle { get; set; } = string.Empty;
        public int Score { get; set; }
        public int Level { get; set; } = 1;
        public TimeSpan PlayTime { get; set; }
        public string? Notes { get; set; }
    }
}