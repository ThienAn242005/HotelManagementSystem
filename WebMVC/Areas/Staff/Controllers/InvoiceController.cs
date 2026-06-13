using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Staff.Controllers
{ 
[Area("Staff")]
public class InvoiceController : Controller
{
    private readonly IInvoiceService _invoiceService;

    public InvoiceController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    public async Task<IActionResult> Index()
    {
        var invoices = await _invoiceService.GetAllAsync();
        return View(invoices);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAsPaid(int id)
    {
        try
        {
            await _invoiceService.MarkAsPaidAsync(id);
            TempData["Success"] = "Đã cập nhật trạng thái hóa đơn và đơn đặt phòng tương ứng.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Lỗi xử lý: " + ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
}