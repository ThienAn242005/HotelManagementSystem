using Application.Interfaces.IServices;
using Application.DTOs;
using Microsoft.AspNetCore.Mvc;
using Domain.Enums;
using System.Security.Claims;

namespace WebMVC.Controllers
{
    [Area("Customer")]
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;
        private readonly ICustomerService _customerService;

        public RoomController(IRoomService roomService, ICustomerService customerService)
        {
            _roomService = roomService;
            _customerService = customerService;
        }

        public async Task<IActionResult> Index(string roomType, decimal? maxPrice)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var customer = await _customerService.GetByUserIdAsync(int.Parse(userId));
                if (customer != null)
                {
                    ViewBag.CurrentTierName = customer.Tier;
                }
            }

            var rooms = await _roomService.GetAllAsync();
            var filteredRooms = rooms.Where(r => r.Status == RoomStatus.Available || r.Status == RoomStatus.Booked).ToList();

            if (!string.IsNullOrEmpty(roomType))
            {
                filteredRooms = filteredRooms.Where(r => r.RoomType.ToString().Contains(roomType)).ToList();
            }

            if (maxPrice.HasValue)
            {
                filteredRooms = filteredRooms.Where(r => r.Price <= maxPrice.Value).ToList();
            }

            return View(filteredRooms);
        }
        [HttpGet]
        public async Task<IActionResult> Latest()
        {
            var rooms = await _roomService.GetAllAsync();

            var latestRooms = rooms
                .OrderByDescending(r => r.Id)
                .Take(6)
                .Select(r => new
                {
                    id = r.Id,
                    roomNumber = r.RoomNumber,
                    roomType = r.RoomType.ToString(),
                    price = r.Price,
                    capacity = r.Capacity,
                    roomImage = r.RoomImage
                });

            return Json(latestRooms);
        }


        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId != null)
            {
                var customer = await _customerService.GetByUserIdAsync(int.Parse(userId));
                ViewBag.CurrentTierName = customer?.Tier;
               
            }

            var room = await _roomService.GetByIdAsync(id);
            if (room == null) return NotFound();

            return View(room);
        }
    }
}