using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductCategoryMvcCore.Models;

namespace ProductCategoryMvcCore.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]


        [Authorize(Roles = "Admin")] // Only users with the "Admin" role
        public IActionResult AdminDashboard()
        {
            ViewData["Message"] = "Welcome, Admin!";
            return View();
        }

        [Authorize(Roles = "User")] // Only users with the "User" role
        public IActionResult UserDashboard()
        {
            ViewData["Message"] = "Welcome, User!";
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        // Custom Access Denied Page
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
