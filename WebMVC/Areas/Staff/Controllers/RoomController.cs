using Application.Interfaces.IServices;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Staff.Controllers
{
    [Area("Staff")]
    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;

        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

        public async Task<IActionResult> Index(string searchTerm, RoomStatus? status)
        {
            var rooms = await _roomService.GetAllAsync();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                rooms = rooms.Where(r => r.RoomNumber.Contains(searchTerm)).ToList();
            }

            if (status.HasValue)
            {
                rooms = rooms.Where(r => r.Status == status.Value).ToList();
            }

            return View(rooms);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id, RoomStatus newStatus)
        {
            await _roomService.UpdateStatusAsync(id, newStatus.ToString());
            return RedirectToAction(nameof(Index));
        }

        public IActionResult QuickBook(int roomId)
        {
            return RedirectToAction("Create", "Booking", new { roomId = roomId });
        }
    }
}