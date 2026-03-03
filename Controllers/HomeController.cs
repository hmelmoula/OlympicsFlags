using Microsoft.AspNetCore.Mvc;
using OlympicsFlags.Data;

namespace OlympicsFlags.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var items = SportsRepository.All
                .OrderBy(x => x.Country)
                .ToList();

            ViewBag.Games = SportsRepository.All
                .Select(x => x.Game)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            ViewBag.Categories = SportsRepository.All
                .Select(x => x.Category)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            ViewBag.Title = "All Countries";
            return View("Flags", items);
        }

        public IActionResult ByGame(string id)
        {
            var items = SportsRepository.All
                .Where(x => x.Game == id)
                .OrderBy(x => x.Country)
                .ToList();

            ViewBag.Games = SportsRepository.All.Select(x => x.Game).Distinct().OrderBy(x => x).ToList();
            ViewBag.Categories = SportsRepository.All.Select(x => x.Category).Distinct().OrderBy(x => x).ToList();

            ViewBag.Title = $"Game: {id}";
            return View("Flags", items);
        }

        public IActionResult ByCategory(string id)
        {
            var items = SportsRepository.All
                .Where(x => x.Category == id)
                .OrderBy(x => x.Country)
                .ToList();

            ViewBag.Games = SportsRepository.All.Select(x => x.Game).Distinct().OrderBy(x => x).ToList();
            ViewBag.Categories = SportsRepository.All.Select(x => x.Category).Distinct().OrderBy(x => x).ToList();

            ViewBag.Title = $"Category: {id}";
            return View("Flags", items);
        }
    }
}