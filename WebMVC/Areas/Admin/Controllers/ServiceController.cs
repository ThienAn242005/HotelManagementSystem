using Application.DTOs;
using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class ServiceController : Controller
    {
        private readonly ISService _serviceService;

        public ServiceController(ISService serviceService)
        {
            _serviceService = serviceService;
        }
        public async Task<IActionResult> Index()
        {
            var services = await _serviceService.GetAllAsync();
            return View(services);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ServiceDto { IsActive = true });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ServiceDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _serviceService.AddAsync(dto);
                TempData["Success"] = "Thêm dịch vụ thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
                return View(dto);
            }
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var service = await _serviceService.GetByIdAsync(id);
            if (service == null) return NotFound();
            return View(service);
        }

  
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ServiceDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _serviceService.Update(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
        }

     
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _serviceService.SoftDeleteAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Không thể xóa dịch vụ này!";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}