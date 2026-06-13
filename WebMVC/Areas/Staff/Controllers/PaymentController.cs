using Application.Interfaces.IServices;
using Domain.Entity;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Staff.Controllers
{
    [Area("Staff")] 
    public class PaymentController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IBookingService _bookingService;
        public PaymentController(IInvoiceService invoiceService, IBookingService bookingService)
        {
            _invoiceService = invoiceService;
            _bookingService = bookingService;
        }
        public async Task<IActionResult> Index()
        {
            var invoices = await _invoiceService.GetAllAsync();
            return View(invoices);
        }


        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int invoiceId)
        {
            try
            {
                await _invoiceService.MarkAsPaidAsync(invoiceId);
                TempData["Success"] = "Xác nhận thanh toán thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi khi cập nhật thanh toán: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}