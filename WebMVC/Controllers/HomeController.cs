using Application.Interfaces.IServices;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IBannerService _bannerService;

        public HomeController(IBannerService bannerService)
        {
            _bannerService = bannerService;
        }

        public async Task<IActionResult> Index()
        {
            var banners = await _bannerService.GetActiveBannersAsync();
            var heroBanners = banners
                .Where(b => b.Position == BannerPosition.Hero)
                .OrderBy(b => b.Position)
                .ToList();

            return View(heroBanners);
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
