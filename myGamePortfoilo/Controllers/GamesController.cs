using Microsoft.AspNetCore.Mvc;
using MyGamePortfolio.Models;
using MyGamePortfolio.Services;

namespace MyGamePortfolio.Controllers
{
    public class GamesController : Controller
    {
        private readonly IGameService _gameService;

        public GamesController(IGameService gameService)
        {
            _gameService = gameService;
        }

        public async Task<IActionResult> Index()
        {
            var games = await _gameService.GetActiveGamesAsync();
            return View(games);
        }

        public async Task<IActionResult> Details(int id)
        {
            var game = await _gameService.GetGameByIdAsync(id);
            if (game == null || !game.IsActive)
            {
                return NotFound();
            }
            return View(game);
        }

        public async Task<IActionResult> Category(string category)
        {
            var games = await _gameService.GetGamesByCategoryAsync(category);
            ViewBag.Category = category;
            return View("Index", games);
        }

        [HttpPost]
        public async Task<IActionResult> Play(int id)
        {
            // Oyun oynama sayısını artır
            await _gameService.IncrementPlayCountAsync(id);
            
            var game = await _gameService.GetGameByIdAsync(id);
            if (game?.GameUrl != null)
            {
                return Redirect(game.GameUrl);
            }
            
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}