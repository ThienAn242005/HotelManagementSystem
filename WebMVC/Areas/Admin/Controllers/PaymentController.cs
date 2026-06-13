using Application.DTOs;
using Application.Interfaces.IServices;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
[Authorize(Roles = "Admin")]
[Area("Admin")]
public class PaymentController : Controller
{
    private readonly IPaymentService _paymentService;
    private readonly IInvoiceService _invoiceService;
    private readonly IVnPayService _vnpayService;

    public PaymentController(
        IPaymentService paymentService,
        IInvoiceService invoiceService,
        IVnPayService vnpayService)
    {
        _paymentService = paymentService;
        _invoiceService = invoiceService;
        _vnpayService = vnpayService;
    }

    public async Task<IActionResult> Index()
    {
        var payments = await _paymentService.GetAllAsync();
        return View(payments);
    }
    [HttpGet]
    public async Task<IActionResult> Process(int invoiceId)
    {
        var invoice = await _invoiceService.GetByIdAsync(invoiceId);
        if (invoice == null) return NotFound();

        if (invoice.IsPaid)
        {
            TempData["Info"] = "Hóa đơn này đã được thanh toán rồi!";
            return RedirectToAction("Index", "Invoice");
        }

        var paymentDto = new PaymentDto
        {
            InvoiceId = invoiceId,
            Amount = invoice.TotalAmount,
            PaymentDate = DateTime.Now
        };

        return View(paymentDto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Process(PaymentDto paymentDto)
    {
        if (!ModelState.IsValid) return View(paymentDto);
        try
        {
            await _paymentService.AddAsync(paymentDto);
            TempData["Success"] = "Thanh toán tiền mặt thành công!";
            return RedirectToAction("Index", "Invoice");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", ex.Message);
            return View(paymentDto);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreatePaymentVnPay(int invoiceId)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        var paymentUrl = await _paymentService.CreateVnPayPaymentUrl(invoiceId, ipAddress);
        return Redirect(paymentUrl);
    }

    [HttpGet]
    public async Task<IActionResult> PaymentCallback()
    {
        var vnpayData = Request.Query.ToDictionary(x => x.Key, x => x.Value.ToString());

        var result = await _paymentService.ProcessVnPayReturn(vnpayData);

        if (result)
        {
            TempData["Success"] = "Thanh toán VNPay thành công!";
        }
        else
        {
            TempData["Error"] = "Thanh toán VNPay thất bại hoặc lỗi chữ ký!";
        }

        return RedirectToAction("Index", "Invoice");
    }
}