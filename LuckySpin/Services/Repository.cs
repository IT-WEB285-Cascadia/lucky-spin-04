using Microsoft.AspNetCore.Mvc;
using LuckySpin.Models;
using LuckySpin.Services;

namespace LuckySpin.Controllers
{
    public class SpinnerController : Controller
    {
        // Step 1: instance variable
        private readonly Repository _repo;

        // Step 2: DI Repository into constructor
        public SpinnerController(Repository repo)
        {
            // Step 3: assign it
            _repo = repo;
        }

        /***
         * Index Action (GET and POST)
         **/
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Player player)
        {
            // Server-side validation check
            if (!ModelState.IsValid)
            {
                return View(player);
            }

            // Save the player in the repository
            _repo.Player = player;

            // Redirect to Spin (GET)
            return RedirectToAction("Spin");
        }

        /***
         * Spin Action (GET only)
         **/
        [HttpGet]
        public IActionResult Spin()
        {
            // Create a new spin (your Spin constructor has no parameters)
            Spin spin = new Spin();

            // Add spin to repository
            _repo.AddSpin(spin);

            // Pass latest spin to the view
            return View("Spin", spin);
        }

        /***
         * LuckList Action (GET only)
         **/
        [HttpGet]
        public IActionResult LuckList()
        {
            // Pass the spins enumerable to the view
            return View(_r_
