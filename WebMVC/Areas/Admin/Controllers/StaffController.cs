using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Enums;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class StaffController : Controller

    {
        private readonly UnitOfWork _unitOfWork;
        private readonly IStaffService _staffService;
        private readonly IUserService _userService;

        public StaffController(IStaffService staffService, IUserService userService, UnitOfWork unitOfWork)
        {
            _staffService = staffService;
            _userService = userService;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index(StaffSearchDto searchDto)
        {
            var staffs = await _staffService.AdvancedSearchAsync(searchDto);
            return View(staffs);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
      
        public async Task<IActionResult> Create(StaffDto staffDto, string username, string password)
        {
            if (!ModelState.IsValid) return View(staffDto);

            try
            {
                var userDto = new UserDto
                {
                    Username = username,
                    Password = password,
                    Email = staffDto.Email,
                    Role = UserRole.Staff,
                    IsActive = true
                };
                await _userService.AddAsync(userDto);
                await _staffService.AddAsync(staffDto);
                await _unitOfWork.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi hệ thống: " + ex.Message);
                return View(staffDto);
            }
        }
        public async Task<IActionResult> Edit(int id)
        {
            var staff = await _staffService.GetByIdAsync(id);
            if (staff == null) return NotFound();
            return View(staff);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StaffDto staffDto)
        {
            if (!ModelState.IsValid) return View(staffDto);

            await _staffService.Update(staffDto);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SoftDelete(int id)
        {
            await _staffService.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}