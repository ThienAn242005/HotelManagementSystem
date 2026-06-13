using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllAsync();
            return View(users.Where(u => u.IsActive).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(Enum.GetValues(typeof(UserRole)));
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _userService.AddAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null) return NotFound();
            ViewBag.Roles = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(Enum.GetValues(typeof(UserRole)), user.Role);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UserDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            await _userService.Update(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Trash()
        {
            var users = await _userService.GetAllAsync();
            return View(users.Where(u => !u.IsActive).ToList());
        }

        [HttpPost]
        public async Task<IActionResult> SoftDelete(int id)
        {
            await _userService.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user != null) { user.IsActive = true; await _userService.Update(user); }
            return RedirectToAction(nameof(Trash));
        }
    }
}