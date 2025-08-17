using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyGamePortfolio.Models;
using MyGamePortfolio.Services;
using System.Security.Claims;

namespace MyGamePortfolio.Controllers
{
    [Authorize]
    public class GameScoresController : Controller
    {
        private readonly IGameScoreService _gameScoreService;
        private readonly IGameService _gameService;

        public GameScoresController(IGameScoreService gameScoreService, IGameService gameService)
        {
            _gameScoreService = gameScoreService;
            _gameService = gameService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveScore([FromBody] GameScoreViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (userId == 0)
            {
                return Unauthorized();
            }

            try
            {
                var success = await _gameScoreService.SaveScoreAsync(model.GameId, userId, model);
                if (success)
                {
                    // Oyun oynama sayısını artır
                    await _gameService.IncrementPlayCountAsync(model.GameId);
                    
                    return Json(new { success = true, message = "Skor başarıyla kaydedildi!" });
                }

                return Json(new { success = false, message = "Skor kaydedilirken bir hata oluştu." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Bir hata oluştu: " + ex.Message });
            }
        }

        public async Task<IActionResult> MyScores()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (userId == 0)
            {
                return Unauthorized();
            }

            var scores = await _gameScoreService.GetUserScoresAsync(userId);
            return View(scores);
        }

        public async Task<IActionResult> Leaderboard(int gameId)
        {
            var game = await _gameService.GetGameByIdAsync(gameId);
            if (game == null)
            {
                return NotFound();
            }

            var topScores = await _gameScoreService.GetTopScoresAsync(gameId, 20);
            ViewBag.Game = game;

            // Kullanıcının en iyi skoru varsa ekle
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (userId > 0)
                {
                    var userBestScore = await _gameScoreService.GetBestScoreAsync(gameId, userId);
                    ViewBag.UserBestScore = userBestScore;
                }
            }

            return View(topScores);
        }

        [HttpGet]
        public async Task<IActionResult> GetGameScores(int gameId, int take = 10)
        {
            try
            {
                var scores = await _gameScoreService.GetTopScoresAsync(gameId, take);
                var result = scores.Select(s => new
                {
                    username = s.User.Username,
                    score = s.Score,
                    level = s.Level,
                    playTime = s.PlayTime.ToString(@"mm\:ss"),
                    playedDate = s.PlayedDate.ToString("dd.MM.yyyy HH:mm")
                });

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetUserBestScore(int gameId)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Json(new { success = false, message = "Giriş yapmanız gerekiyor." });
            }

            try
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
                if (userId == 0)
                {
                    return Json(new { success = false, message = "Geçersiz kullanıcı." });
                }

                var bestScore = await _gameScoreService.GetBestScoreAsync(gameId, userId);
                if (bestScore == null)
                {
                    return Json(new { success = false, message = "Henüz skor bulunamadı." });
                }

                var result = new
                {
                    score = bestScore.Score,
                    level = bestScore.Level,
                    playTime = bestScore.PlayTime.ToString(@"mm\:ss"),
                    playedDate = bestScore.PlayedDate.ToString("dd.MM.yyyy HH:mm")
                };

                return Json(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}