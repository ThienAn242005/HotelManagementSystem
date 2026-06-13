using Application.DTOs;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class ServiceController : Controller
    {
        private readonly ISService _hService; 
        private readonly IBSService _bookingService;

        public ServiceController(ISService hService, IBSService bookingService)
        {
            _hService = hService;
            _bookingService = bookingService;
        }
        public async Task<IActionResult> OrderService(int bookingId)
        {
            var services = await _hService.GetAllAsync();
            ViewBag.BookingId = bookingId;
            return View(services);
        }
        [HttpPost]
        public async Task<IActionResult> AddToBooking(int bookingId, int serviceId, int quantity)
        {
            try
            {
                var dto = new BookingServiceDto
                {
                    BookingId = bookingId,
                    ServiceId = serviceId,
                    Quantity = quantity
                };

                await _bookingService.AddAsync(dto);
                TempData["Success"] = "Đã gửi yêu cầu dịch vụ!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }

            return RedirectToAction("Details", "MyBooking", new { id = bookingId });
        }
    }
}