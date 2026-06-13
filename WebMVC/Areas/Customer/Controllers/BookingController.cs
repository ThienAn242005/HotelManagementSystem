    using Application.DTOs;
    using Application.Interfaces.IServices;
    using Domain.Enums;
    using Infrastructure.Services;
    using Microsoft.AspNetCore.Mvc;

    namespace WebMVC.Areas.Customer.Controllers
    {
        [Area("Customer")]
        public class BookingController : Controller
        {
            private readonly IBookingService _bookingService;
            private readonly IRoomService _roomService;
            private readonly ICustomerService _customerService;

            public BookingController(IBookingService bookingService, IRoomService roomService, ICustomerService customerService)
            {
                _bookingService = bookingService;
                _roomService = roomService;
                _customerService = customerService;
            }

            [HttpGet]
            public async Task<IActionResult> Create(int roomId)
            {
                var room = await _roomService.GetByIdAsync(roomId);
                if (room == null)
                {
                    TempData["Error"] = "Không tìm thấy thông tin phòng.";
                    return RedirectToAction("Index", "Room");
                }

                var dto = new BookingDto
                {
                    RoomId = roomId,
                    RoomNumber = room.RoomNumber,
                    TotalAmount = room.Price,
                    CheckinDate = DateTime.Now.Date,
                    CheckoutDate = DateTime.Now.Date.AddDays(1),
                    NumberOfGuest = 1
                };

                return View(dto);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(BookingDto dto)
            {
                var customerId = HttpContext.Session.GetInt32("CustomerId");
                if (customerId == null) return RedirectToAction("Login", "Account", new { area = "" });

                try
                {
                    if (dto.CheckoutDate.Date <= dto.CheckinDate.Date)
                        throw new Exception("Ngày trả phòng phải sau ngày nhận ít nhất 1 ngày.");

                    var isAvailable = await _bookingService.CheckAvailabilityAsync(dto.RoomId, dto.CheckinDate, dto.CheckoutDate);
                    if (!isAvailable)
                        throw new Exception($"Phòng {dto.RoomNumber} đã có khách đặt từ {dto.CheckinDate:dd/MM} đến {dto.CheckoutDate:dd/MM}.");

                    dto.CustomerId = customerId.Value;
                    var bookingId = await _bookingService.AddAsync(dto);
                    var booking = await _bookingService.GetByIdAsync(bookingId);

                    if (booking?.Invoice != null && booking.Invoice.AmountToPay > 0)
                    {
                        TempData["Success"] = "Đặt phòng thành công! Vui lòng thanh toán tiền cọc.";
                        return RedirectToAction("History", "Profile", new { area = "Customer", invoiceId = booking.InvoiceId });
                    }

                    TempData["Success"] = "Đặt phòng thành công!";
                    return RedirectToAction("History", "Profile", new { area = "Customer" });
                }
                catch (Exception ex)
                {
                    TempData["Error"] = ex.Message;
                    return RedirectToAction("Create", new { roomId = dto.RoomId });
                }
            }
        }
    }