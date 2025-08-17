using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGamePortfolio.Models;
using MyGamePortfolio.Services;
using MyGamePortfolio.Data;
using Microsoft.EntityFrameworkCore;

namespace MyGamePortfolio.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IGameService _gameService;
        private readonly IGameScoreService _gameScoreService;
        private readonly ApplicationDbContext _context;

        public AdminController(IGameService gameService, IGameScoreService gameScoreService, ApplicationDbContext context)
        {
            _gameService = gameService;
            _gameScoreService = gameScoreService;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var games = await _gameService.GetAllGamesAsync();
            var totalUsers = await _context.Users.CountAsync();
            var totalPlays = await _context.GameScores.CountAsync();
            var totalGames = games.Count();
            var activeGames = games.Count(g => g.IsActive);

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalPlays = totalPlays;
            ViewBag.TotalGames = totalGames;
            ViewBag.ActiveGames = activeGames;
            ViewBag.RecentPlays = await _context.GameScores
                .Include(gs => gs.Game)
                .Include(gs => gs.User)
                .OrderByDescending(gs => gs.PlayedDate)
                .Take(5)
                .ToListAsync();

            return View(games);
        }

        [HttpGet]
        public IActionResult CreateGame()
        {
            return View(new GameCreateEditViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGame(GameCreateEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _gameService.CreateGameAsync(model);
                TempData["SuccessMessage"] = "Oyun başarıyla oluşturuldu.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Oyun oluşturulurken bir hata oluştu: " + ex.Message);
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditGame(int id)
        {
            var game = await _gameService.GetGameByIdAsync(id);
            if (game == null)
            {
                return NotFound();
            }

            var model = new GameCreateEditViewModel
            {
                Id = game.Id,
                Title = game.Title,
                ShortDescription = game.ShortDescription,
                Description = game.Description,
                ImageUrl = game.ImageUrl,
                GameUrl = game.GameUrl,
                GitHubUrl = game.GitHubUrl,
                Category = game.Category,
                Status = game.Status,
                IsActive = game.IsActive,
                TechnologiesString = string.Join(", ", game.Technologies),
                ScreenshotsString = string.Join(", ", game.Screenshots)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditGame(int id, GameCreateEditViewModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var success = await _gameService.UpdateGameAsync(id, model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Oyun başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, "Oyun bulunamadı.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Oyun güncellenirken bir hata oluştu: " + ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGame(int id)
        {
            try
            {
                var success = await _gameService.DeleteGameAsync(id);
                if (success)
                {
                    TempData["SuccessMessage"] = "Oyun başarıyla silindi.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Oyun bulunamadı.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Oyun silinirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleGameStatus(int id)
        {
            try
            {
                var success = await _gameService.ToggleGameStatusAsync(id);
                if (success)
                {
                    TempData["SuccessMessage"] = "Oyun durumu güncellendi.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Oyun bulunamadı.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Oyun durumu güncellenirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> GameDetails(int id)
        {
            var game = await _gameService.GetGameByIdAsync(id);
            if (game == null)
            {
                return NotFound();
            }

            var scores = await _gameScoreService.GetGameScoresAsync(id);
            ViewBag.Scores = scores;
            ViewBag.TopScores = await _gameScoreService.GetTopScoresAsync(id, 10);

            return View(game);
        }

        public async Task<IActionResult> Users()
        {
            var users = await _context.Users
                .Include(u => u.GameScores)
                .OrderByDescending(u => u.CreatedDate)
                .ToListAsync();

            return View(users);
        }

        public async Task<IActionResult> UserDetails(int id)
        {
            var user = await _context.Users
                .Include(u => u.GameScores)
                .ThenInclude(gs => gs.Game)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user != null && user.Role != UserRole.Admin) // Admin kullanıcıları devre dışı bırakma
                {
                    user.IsActive = !user.IsActive;
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Kullanıcı durumu güncellendi.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Kullanıcı bulunamadı veya admin kullanıcısı devre dışı bırakılamaz.";
                }
            }
            catch (Exception)
            {
                TempData["ErrorMessage"] = "Kullanıcı durumu güncellenirken bir hata oluştu.";
            }

            return RedirectToAction(nameof(Users));
        }

        public async Task<IActionResult> Analytics()
        {
            var analytics = new
            {
                TotalGames = await _context.Games.CountAsync(),
                ActiveGames = await _context.Games.CountAsync(g => g.IsActive),
                TotalUsers = await _context.Users.CountAsync(u => u.Role == UserRole.User),
                TotalPlays = await _context.GameScores.CountAsync(),
                TotalPlayTime = await _context.GameScores.SumAsync(gs => gs.PlayTime.TotalMinutes),
                MostPlayedGames = await _context.Games
                    .OrderByDescending(g => g.PlayCount)
                    .Take(5)
                    .Select(g => new { g.Title, g.PlayCount })
                    .ToListAsync(),
                RecentActivities = await _context.GameScores
                    .Include(gs => gs.Game)
                    .Include(gs => gs.User)
                    .OrderByDescending(gs => gs.PlayedDate)
                    .Take(10)
                    .Select(gs => new 
                    { 
                        gs.PlayedDate, 
                        gs.Game.Title, 
                        gs.User.Username, 
                        gs.Score 
                    })
                    .ToListAsync(),
                MonthlyStats = await _context.GameScores
                    .Where(gs => gs.PlayedDate >= DateTime.UtcNow.AddMonths(-12))
                    .GroupBy(gs => new { gs.PlayedDate.Year, gs.PlayedDate.Month })
                    .Select(g => new 
                    { 
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        Count = g.Count() 
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .ToListAsync()
            };

            return View(analytics);
        }
    }
}