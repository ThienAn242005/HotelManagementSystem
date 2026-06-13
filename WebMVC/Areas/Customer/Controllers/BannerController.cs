using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class BannerController : Controller
    {
        private readonly AppDbContext _context;

        public BannerController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Active()
        {
            var banners = _context.Banners
                .Where(b => b.IsActive)
                .OrderBy(b => b.Position)
                .Select(b => new {
                    b.Title,
                    b.Subtitle,
                    b.Image,
                    b.Link
                })
                .ToList();

            return Json(banners);
        }
    }

}
