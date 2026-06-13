using Application.DTOs;
using Application.Interfaces.IServices;
using Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using X.PagedList;
namespace WebMVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class RoomController : Controller
    {

        private readonly IRoomService _roomService;
        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }

public async Task<IActionResult> Index(RoomSearchDto searchDto, int? page)
    {
        int pageSize = 10;
        int pageNumber = page ?? 1;

        var rooms = await _roomService.AdvancedSearchAsync(searchDto);

        var pagedList = rooms.ToPagedList(pageNumber, pageSize);

        return View(pagedList);
    }

    public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RoomDto roomDto)
        {
            if (!ModelState.IsValid)
            {
                return View(roomDto);
            }

            await _roomService.AddAsync(roomDto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var room = await _roomService.GetByIdAsync(id);
            if (room == null)
            {
                return NotFound();
            }
            return View(room);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(RoomDto roomDto)
        {
            if (!ModelState.IsValid)
            {
                return View(roomDto);
            }

            await _roomService.Update(roomDto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDelete(int id)
        {
            await _roomService.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HardDelete(int id)
        {
            await _roomService.HardDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Trash(RoomSearchDto searchDto)
        {
            var deletedRooms = await _roomService.GetDeletedRoomsAsync(searchDto);
            return View(deletedRooms);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Restore(int id)
        {
            await _roomService.RestoreAsync(id);
            return RedirectToAction(nameof(Trash));
        }
    }
}