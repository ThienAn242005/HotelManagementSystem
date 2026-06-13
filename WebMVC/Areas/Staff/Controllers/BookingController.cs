using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Staff.Controllers
{
    [Area("Staff")]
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

        public async Task<IActionResult> Index(int? roomId)
        {
            var bookings = await _bookingService.GetAllAsync();

            if (roomId.HasValue && roomId > 0)
            {
                bookings = bookings.Where(b => b.RoomId == roomId.Value).ToList();
                ViewBag.CurrentRoomFilter = roomId;
            }

            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookingDto dto)
        {
  
            System.Diagnostics.Debug.WriteLine(">>>> ĐÃ NHẬN REQUEST POST CREATE <<<<");
            Console.WriteLine(">>>> ĐÃ NHẬN REQUEST POST CREATE <<<<");

            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors)
                                                  .Select(e => e.ErrorMessage).ToList();

                    System.Diagnostics.Debug.WriteLine("!!! LỖI VALIDATION: " + string.Join(" | ", errors));
                    foreach (var error in errors)
                    {
                        ModelState.AddModelError("", "Lỗi chi tiết: " + error);
                    }
                }

                if (ModelState.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine($"--> Kiểm tra khách hàng: ID={dto.CustomerId}");

                    if (dto.CustomerId == 0)
                    {
                        System.Diagnostics.Debug.WriteLine("--> Đang tạo khách mới...");
                        var newCustomer = new CustomerDto
                        {
                            FullName = dto.CustomerName,
                            PhoneNumber = dto.CustomerPhone,
                            Email = dto.CustomerEmail
                        };
                        var createdCustomer = await _customerService.AddAsync(newCustomer);
                        dto.CustomerId = createdCustomer.Id;
                    }

                    System.Diagnostics.Debug.WriteLine($"--> Kiểm tra phòng trống: RoomId={dto.RoomId}");
                    bool isAvailable = await _bookingService.CheckAvailabilityAsync(dto.RoomId, dto.CheckinDate, dto.CheckoutDate);

                    if (!isAvailable)
                    {
                        System.Diagnostics.Debug.WriteLine("!!! PHÒNG ĐÃ BỊ ĐẶT");
                        ModelState.AddModelError("", "Phòng đã được đặt trong khoảng thời gian này.");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("--> Đang lưu đơn đặt phòng...");
                        await _bookingService.AddAsync(dto);
                        System.Diagnostics.Debug.WriteLine(">>>> THÀNH CÔNG RỒI! <<<<");
                        TempData["Success"] = "Tạo đơn đặt phòng thành công!";
                        return RedirectToAction(nameof(Index));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("!!!!!!!! LỖI CRASH: " + ex.Message);
                System.Diagnostics.Debug.WriteLine("STACK TRACE: " + ex.StackTrace);
                ModelState.AddModelError("", "Lỗi hệ thống nghiêm trọng: " + ex.Message);
            }

    
            ViewBag.Customers = await _customerService.GetAllAsync();
            var rooms = await _roomService.GetAllAsync();
            ViewBag.Rooms = rooms.Where(r => r.Status == RoomStatus.Available).ToList();
            ViewBag.Room = rooms.FirstOrDefault(r => r.Id == dto.RoomId);

            return View(dto);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? roomId)
        {

            ViewBag.Customers = await _customerService.GetAllAsync();

       
            var rooms = await _roomService.GetAllAsync();
            ViewBag.Rooms = rooms.Where(r => r.Status == RoomStatus.Available).ToList();

            if (roomId.HasValue)
            {
                ViewBag.Room = rooms.FirstOrDefault(r => r.Id == roomId.Value);
            }
            var dto = new BookingDto
            {
                RoomId = roomId ?? 0,
                CheckinDate = DateTime.Now,
                CheckoutDate = DateTime.Now.AddDays(1),
                NumberOfGuest = 1
            };

            return View(dto);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckIn(int id)
        {
            await _bookingService.CheckInAsync(id);
            TempData["Success"] = "Check-in thành công";

         
            return Redirect("/Staff/Room");
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null)
                return NotFound();

            return View(booking);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CheckOut(int id)
        {
            var invoiceId = await _bookingService.CheckOutAsync(id);

            TempData["Success"] = "Check-out thành công, chuyển sang thanh toán";

            return RedirectToAction(
                "Index",
                "Room",
                new { area = "Staff", invoiceId = invoiceId }
            );
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            await _bookingService.UpdateStatusAsync(id, BookingStatus.Confirmed);
            TempData["Success"] = "Đã xác nhận booking";
            return RedirectToAction(nameof(Index));
        }
    }
}
