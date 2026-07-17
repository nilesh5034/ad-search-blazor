using AdSearchUserMVC.Models;
using AdSearchUserMVC.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AdSearchUserMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserService _userService;
        private readonly AdService _adService;

        public HomeController(UserService userService, AdService adService)
        {
            _userService = userService;
            _adService = adService;
        }

        public IActionResult Index()
        {
            return View();
        }

        // AJAX API Endpoints
        [HttpGet]
        public IActionResult SearchAdsAjax(string? searchTerm)
        {
            var results = _adService.SearchAds(searchTerm);
            return Json(new
            {
                success = true,
                count = results.Count(),
                searchTerm = searchTerm,
                data = results.Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Description,
                    a.Price,
                    a.Category,
                    a.UserId,
                    a.CreatedDate
                }).ToList()
            });
        }

        [HttpGet]
        public IActionResult GetUserDetailsAjax(int id)
        {
            var user = _userService.GetUserById(id);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            var userAds = _adService.GetAdsByUser(id);
            return Json(new
            {
                success = true,
                data = new
                {
                    user = new
                    {
                        user.Id,
                        user.Username,
                        user.FullName,
                        user.Email,
                        user.City,
                        user.CreatedDate,
                        user.IsActive
                    },
                    ads = userAds.Select(a => new
                    {
                        a.Id,
                        a.Title,
                        a.Description,
                        a.Price,
                        a.Category,
                        a.CreatedDate
                    }).ToList()
                }
            });
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
