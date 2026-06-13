using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IBookingService _bookingService;

        public InvoiceController(IInvoiceService invoiceService, IBookingService bookingService)
        {
            _invoiceService = invoiceService;
            _bookingService = bookingService;
        }

        public async Task<IActionResult> Index()
        {
            var invoices = await _invoiceService.GetAllAsync();
            return View(invoices);
        }
        public async Task<IActionResult> Details(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();
            return View(invoice);
        }
        [HttpPost]
        public async Task<IActionResult> CreateFromBooking(int bookingId)
        {
            try
            {

                await _invoiceService.CreateInvoiceFromBookingAsync(bookingId);
                TempData["Success"] = "Đã xuất hóa đơn thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.InnerException?.Message ?? ex.Message;
                return RedirectToAction("Details", "Booking", new { id = bookingId });
            }
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var invoice = await _invoiceService.GetByIdAsync(id);
            if (invoice == null) return NotFound();

            if (invoice.IsPaid)
            {
                TempData["Info"] = "Hóa đơn đã thanh toán không nên chỉnh sửa.";
            }

            return View(invoice);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Application.DTOs.InvoiceDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _invoiceService.Update(dto);

                TempData["Success"] = "Cập nhật hóa đơn thành công!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi cập nhật: " + ex.Message;
                return View(dto);
            }
        }
        [HttpPost]
        public async Task<IActionResult> MarkAsPaid(int id)
        {
            try
            {
                await _invoiceService.MarkAsPaidAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return RedirectToAction(nameof(Index));
            }
        }
    }
}