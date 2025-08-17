using Microsoft.EntityFrameworkCore;
using MyGamePortfolio.Data;
using MyGamePortfolio.Models;
using System.Security.Cryptography;
using System.Text;

namespace MyGamePortfolio.Services
{
    public interface IUserService
    {
        Task<User?> AuthenticateAsync(string username, string password);
        Task<User?> GetByIdAsync(int id);
        Task<User?> GetByUsernameAsync(string username);
        Task<bool> RegisterAsync(RegisterViewModel model);
        Task<bool> UsernameExistsAsync(string username);
        Task<bool> EmailExistsAsync(string email);
        string HashPassword(string password);
        Task UpdateLastLoginAsync(int userId);
    }

    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            var hashedPassword = HashPassword(password);
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && 
                                        u.PasswordHash == hashedPassword && 
                                        u.IsActive);
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FindAsync(id);
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {
            if (await UsernameExistsAsync(model.Username) || await EmailExistsAsync(model.Email))
                return false;

            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PasswordHash = HashPassword(model.Password),
                Role = UserRole.User,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        public string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password + "MyGamePortfolio_Salt"));
            return Convert.ToBase64String(hashedBytes);
        }

        public async Task UpdateLastLoginAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.LastLoginDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
        }
    }

    public interface IGameService
    {
        Task<IEnumerable<Game>> GetAllGamesAsync();
        Task<IEnumerable<Game>> GetActiveGamesAsync();
        Task<IEnumerable<Game>> GetGamesByCategoryAsync(string category);
        Task<Game?> GetGameByIdAsync(int id);
        Task<Game> CreateGameAsync(GameCreateEditViewModel model);
        Task<bool> UpdateGameAsync(int id, GameCreateEditViewModel model);
        Task<bool> DeleteGameAsync(int id);
        Task<bool> ToggleGameStatusAsync(int id);
        Task IncrementPlayCountAsync(int gameId);
        Task<IEnumerable<string>> GetCategoriesAsync();
    }

    public class GameService : IGameService
    {
        private readonly ApplicationDbContext _context;

        public GameService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Game>> GetAllGamesAsync()
        {
            return await _context.Games
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Game>> GetActiveGamesAsync()
        {
            return await _context.Games
                .Where(g => g.IsActive)
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Game>> GetGamesByCategoryAsync(string category)
        {
            return await _context.Games
                .Where(g => g.IsActive && g.Category.ToLower() == category.ToLower())
                .OrderByDescending(g => g.CreatedDate)
                .ToListAsync();
        }

        public async Task<Game?> GetGameByIdAsync(int id)
        {
            return await _context.Games.FindAsync(id);
        }

        public async Task<Game> CreateGameAsync(GameCreateEditViewModel model)
        {
            var game = new Game
            {
                Title = model.Title,
                ShortDescription = model.ShortDescription,
                Description = model.Description,
                ImageUrl = model.ImageUrl,
                GameUrl = model.GameUrl,
                GitHubUrl = model.GitHubUrl,
                Category = model.Category,
                Status = model.Status,
                IsActive = model.IsActive,
                CreatedDate = DateTime.UtcNow,
                PlayCount = 0
            };

            // Parse technologies
            if (!string.IsNullOrEmpty(model.TechnologiesString))
            {
                game.Technologies = model.TechnologiesString
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.Trim())
                    .ToList();
            }

            // Parse screenshots
            if (!string.IsNullOrEmpty(model.ScreenshotsString))
            {
                game.Screenshots = model.ScreenshotsString
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToList();
            }

            _context.Games.Add(game);
            await _context.SaveChangesAsync();
            return game;
        }

        public async Task<bool> UpdateGameAsync(int id, GameCreateEditViewModel model)
        {
            var game = await _context.Games.FindAsync(id);
            if (game == null) return false;

            game.Title = model.Title;
            game.ShortDescription = model.ShortDescription;
            game.Description = model.Description;
            game.ImageUrl = model.ImageUrl;
            game.GameUrl = model.GameUrl;
            game.GitHubUrl = model.GitHubUrl;
            game.Category = model.Category;
            game.Status = model.Status;
            game.IsActive = model.IsActive;

            // Parse technologies
            if (!string.IsNullOrEmpty(model.TechnologiesString))
            {
                game.Technologies = model.TechnologiesString
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.Trim())
                    .ToList();
            }

            // Parse screenshots
            if (!string.IsNullOrEmpty(model.ScreenshotsString))
            {
                game.Screenshots = model.ScreenshotsString
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(s => s.Trim())
                    .ToList();
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteGameAsync(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game == null) return false;

            _context.Games.Remove(game);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleGameStatusAsync(int id)
        {
            var game = await _context.Games.FindAsync(id);
            if (game == null) return false;

            game.IsActive = !game.IsActive;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task IncrementPlayCountAsync(int gameId)
        {
            var game = await _context.Games.FindAsync(gameId);
            if (game != null)
            {
                game.PlayCount++;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<string>> GetCategoriesAsync()
        {
            return await _context.Games
                .Where(g => g.IsActive)
                .Select(g => g.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }
    }

    public interface IGameScoreService
    {
        Task<bool> SaveScoreAsync(int gameId, int userId, GameScoreViewModel scoreModel);
        Task<IEnumerable<GameScore>> GetUserScoresAsync(int userId);
        Task<IEnumerable<GameScore>> GetGameScoresAsync(int gameId);
        Task<GameScore?> GetBestScoreAsync(int gameId, int userId);
        Task<IEnumerable<GameScore>> GetTopScoresAsync(int gameId, int count = 10);
    }

    public class GameScoreService : IGameScoreService
    {
        private readonly ApplicationDbContext _context;

        public GameScoreService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<bool> SaveScoreAsync(int gameId, int userId, GameScoreViewModel scoreModel)
        {
            var gameScore = new GameScore
            {
                GameId = gameId,
                UserId = userId,
                Score = scoreModel.Score,
                Level = scoreModel.Level,
                PlayTime = scoreModel.PlayTime,
                Notes = scoreModel.Notes,
                PlayedDate = DateTime.UtcNow
            };

            _context.GameScores.Add(gameScore);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<GameScore>> GetUserScoresAsync(int userId)
        {
            return await _context.GameScores
                .Include(gs => gs.Game)
                .Where(gs => gs.UserId == userId)
                .OrderByDescending(gs => gs.PlayedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<GameScore>> GetGameScoresAsync(int gameId)
        {
            return await _context.GameScores
                .Include(gs => gs.User)
                .Where(gs => gs.GameId == gameId)
                .OrderByDescending(gs => gs.Score)
                .ThenByDescending(gs => gs.PlayedDate)
                .ToListAsync();
        }

        public async Task<GameScore?> GetBestScoreAsync(int gameId, int userId)
        {
            return await _context.GameScores
                .Where(gs => gs.GameId == gameId && gs.UserId == userId)
                .OrderByDescending(gs => gs.Score)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<GameScore>> GetTopScoresAsync(int gameId, int count = 10)
        {
            return await _context.GameScores
                .Include(gs => gs.User)
                .Where(gs => gs.GameId == gameId)
                .OrderByDescending(gs => gs.Score)
                .ThenByDescending(gs => gs.PlayedDate)
                .Take(count)
                .ToListAsync();
        }
    }
}