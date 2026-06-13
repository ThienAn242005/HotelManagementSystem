using Application.DTOs;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Staff.Controllers
{
    [Area("Staff")]
    [Authorize(Roles = "Staff")]
    public class BookingServiceController : Controller
    {
        private readonly ISService _serviceService;
        private readonly IBSService _bookingService;
        private readonly ILogger<BookingServiceController> _logger;


        public BookingServiceController(
            ISService serviceService,
            IBSService bookingService,
            ILogger<BookingServiceController> logger)
        {
            _serviceService = serviceService;
            _bookingService = bookingService;
            _logger = logger;
        }
        [HttpGet]
        public async Task<IActionResult> Create(int bookingId)
        {
            var services = await _serviceService.GetAllAsync();
            ViewBag.BookingId = bookingId;
            return View(services);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int bookingId,
            int serviceId,
            int quantity)
        {
            if (quantity <= 0)
            {
                TempData["Error"] = "Số lượng không hợp lệ";
                return RedirectToAction(nameof(Create), new { bookingId });
            }

            var dto = new BookingServiceDto
            {
                BookingId = bookingId,
                ServiceId = serviceId,
                Quantity = quantity
            };

            await _bookingService.AddAsync(dto);

            TempData["Success"] = "Đã thêm dịch vụ cho booking";
            return RedirectToAction("Details", "Booking", new { area = "Staff", id = bookingId });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int bookingId)
        {
            Console.WriteLine($"DELETE ServiceId={id}, BookingId={bookingId}");

            try
            {
                _logger.LogInformation("DELETE BookingService START | ServiceId={Id}, BookingId={BookingId}", id, bookingId);

                await _bookingService.HardDeleteAsync(id);

                _logger.LogInformation("DELETE BookingService SUCCESS | ServiceId={Id}", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "DELETE BookingService FAILED | ServiceId={Id}, BookingId={BookingId}",
                    id, bookingId
                );

                throw;
            }

            return RedirectToAction(
                "Details",
                "Booking",
                new { area = "Staff", id = bookingId }
            );
        }

    }
}
