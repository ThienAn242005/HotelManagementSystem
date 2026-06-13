using Application.DTOs;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebMVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;
        private readonly IInvoiceService _invoiceService;

        public BookingController(
            IBookingService bookingService,
            ICustomerService customerService,
            IRoomService roomService,
            IInvoiceService invoiceService)
        {
            _bookingService = bookingService;
            _customerService = customerService;
            _roomService = roomService;
            _invoiceService = invoiceService;
        }

        public async Task<IActionResult> Index()
        {
            var bookings = await _bookingService.GetAllAsync();
            return View(bookings);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadViewBags();
            var dto = new BookingDto
            {
                CheckinDate = DateTime.Now,
                CheckoutDate = DateTime.Now.AddDays(1)
            };
            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingDto dto)
        {
            if (!ModelState.IsValid)
            {
                await LoadViewBags();
                return View(dto);
            }

            if (dto.CheckoutDate <= dto.CheckinDate)
            {
                ModelState.AddModelError("", "Ngày trả phòng phải sau ngày nhận phòng!");
                await LoadViewBags();
                return View(dto);
            }

            try
            {
                var bookingId = await _bookingService.AddAsync(dto);
                var invoiceId = await _invoiceService.CreateInvoiceFromBookingAsync(bookingId);

                TempData["Success"] = "Đặt phòng thành công!";
                return RedirectToAction("Process", "Payment", new { invoiceId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                await LoadViewBags();
                return View(dto);
            }
        }

        private async Task LoadViewBags()
        {
            var customers = await _customerService.GetAllAsync();
            var rooms = await _roomService.GetAllAsync();
            ViewBag.Customers = new SelectList(customers, "Id", "FullName");
            ViewBag.Rooms = new SelectList(rooms, "Id", "RoomNumber");
        }
    }
}