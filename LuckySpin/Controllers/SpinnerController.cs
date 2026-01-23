using Microsoft.AspNetCore.Mvc;
using LuckySpin.Models;
using LuckySpin.Services;

namespace LuckySpin.Controllers
{
    public class SpinnerController : Controller
    {
        private readonly Repository _repo;

        public SpinnerController(Repository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Player player)
        {
            if (!ModelState.IsValid)
            {
                return View(player);
            }

            _repo.Player = player;

            return RedirectToAction("Spin");
        }

        [HttpGet]
        public IActionResult Spin()
        {
            Spin spin = new Spin();

            _repo.AddSpin(spin);

            return View("Spin", spin);
        }

        [HttpGet]
        public IActionResult LuckList()
        {
            // Added ViewBag data for LuckList view
            ViewBag.Player = _repo.Player;
            ViewBag.PlayerName = _repo.Player?.FirstName;
            ViewBag.PlayerLuck = _repo.Player?.Luck;

            return View(_repo.PlayerSpins);
        }
    }
}
