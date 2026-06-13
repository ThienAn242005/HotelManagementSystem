using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace WebMVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class AdminDashboardController : Controller
    {
        private readonly IUserService _userService;
        private readonly IRoomService _roomService;
        private readonly IBookingService _bookingService;
        private readonly IInvoiceService _invoiceService;

        public AdminDashboardController(
            IUserService userService,
            IRoomService roomService,
            IBookingService bookingService,
            IInvoiceService invoiceService)
        {
            _userService = userService;
            _roomService = roomService;
            _bookingService = bookingService;
            _invoiceService = invoiceService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllAsync();
            var rooms = await _roomService.GetAllAsync();
            var bookings = await _bookingService.GetAllAsync();
            var invoices = await _invoiceService.GetAllAsync();
            ViewBag.TotalUsers = users.Count();
            ViewBag.TotalRooms = rooms.Count();
            ViewBag.TotalBookings = bookings.Count();
            ViewBag.TotalRevenue = invoices.Sum(i => i.TotalAmount);
            var revenueByMonth = invoices
                .Where(i => i.CreatedAt.Year == DateTime.Now.Year)
                .GroupBy(i => i.CreatedAt.Month)
                .Select(g => new { Month = g.Key, Amount = g.Sum(i => i.TotalAmount) })
                .OrderBy(g => g.Month)
                .ToList();
            var chartData = new decimal[12];
            foreach (var item in revenueByMonth)
            {
                chartData[item.Month - 1] = item.Amount;
            }

            ViewBag.RevenueData = chartData;

            return View();
        }
    }
}