using Application.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;
namespace WebMVC.Areas.Customer.Controllers;
[Area("Customer")]
public class PaymentController : Controller
{
	private readonly IPaymentService _paymentService;

	public PaymentController(IPaymentService paymentService)
	{
		_paymentService = paymentService;
	}
	public async Task<IActionResult> CreatePayment(int invoiceId)
	{
		try
		{
			var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
			var paymentUrl = await _paymentService.CreateVnPayPaymentUrl(invoiceId, ipAddress);
			return Redirect(paymentUrl);
		}
		catch (Exception ex)
		{
			TempData["Error"] = "Không thể tạo giao dịch thanh toán: " + ex.Message;
			return RedirectToAction("Index", "MyBooking");
		}
	}

	public async Task<IActionResult> VnPayReturn()
	{
		var vnpayData = new Dictionary<string, string>();
		foreach (var key in Request.Query.Keys)
		{
			vnpayData.Add(key, Request.Query[key]);
		}

		bool result = await _paymentService.ProcessVnPayReturn(vnpayData);

		if (result)
		{
			TempData["Success"] = "Thanh toán thành công!";
		}
		else
		{
			TempData["Error"] = "Thanh toán thất bại hoặc chữ ký không hợp lệ.";
		}

		return RedirectToAction("Index", "MyBooking");
	}
}