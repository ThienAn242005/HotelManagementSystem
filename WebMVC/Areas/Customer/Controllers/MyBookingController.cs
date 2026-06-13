using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class MyBookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public MyBookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");

            if (!customerId.HasValue)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var bookings = await _bookingService.GetByCustomerIdAsync(customerId.Value);
            return View(bookings);
        }

        public async Task<IActionResult> Details(int id)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");

            if (!customerId.HasValue)
            {
                return RedirectToAction("Login", "Account", new { area = "" });
            }

            var booking = await _bookingService.GetByIdAsync(id);

            if (booking == null)
            {
                return NotFound();
            }

            if (booking.CustomerId != customerId.Value)
            {
                TempData["Error"] = "Bạn không có quyền truy cập thông tin đơn đặt phòng này.";
                return RedirectToAction(nameof(Index));
            }

            return View(booking);
        }
    }
}