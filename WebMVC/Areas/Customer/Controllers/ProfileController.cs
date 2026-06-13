using Application.Interfaces.IServices;
using Application.DTOs;
using Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace WebApi.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Route("customer/[controller]")]
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly IBookingService _bookingService;

        public ProfileController(ICustomerService customerService, IBookingService bookingService)
        {
            _customerService = customerService;
            _bookingService = bookingService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction("Logout", "Account", new { area = "" });

            PrepareTierMetadata(customer);
            return View(customer);
        }

        [HttpGet("history")]
        public async Task<IActionResult> Bookings()
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction("Logout", "Account", new { area = "" });

            var bookings = await _bookingService.GetByCustomerIdAsync(customer.Id);
            PrepareTierMetadata(customer);
            return View(bookings);
        }

        [HttpGet("booking-detail/{id}")]
        public async Task<IActionResult> BookingDetail(int id)
        {
            var customer = await GetCurrentCustomerAsync();
            if (customer == null) return RedirectToAction("Logout", "Account", new { area = "" });

            var booking = await _bookingService.GetByIdAsync(id);
            if (booking == null || booking.CustomerId != customer.Id) return NotFound();

            return View(booking);
        }

		[HttpPost("update")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Update(CustomerDto dto)
		{
			try
			{
				var customer = await GetCurrentCustomerAsync();

				if (customer == null || customer.Id != dto.Id)
				{
					TempData["NotifyError"] = "Bạn không có quyền thực hiện hành động này.";
					return RedirectToAction(nameof(Index));
				}

	
				if (string.IsNullOrEmpty(dto.IdentityNumber))
				{
					TempData["NotifyError"] = "Số CCCD không được để trống.";
					return RedirectToAction(nameof(Index));
				}

				await _customerService.Update(dto);

				TempData["NotifySuccess"] = "Cập nhật thông tin thành công.";
			}
			catch (Exception ex)
			{
	
				TempData["NotifyError"] = "Có lỗi xảy ra trong quá trình lưu dữ liệu: " + ex.Message;
			}

			return RedirectToAction(nameof(Index));
		}

		private async Task<CustomerDto?> GetCurrentCustomerAsync()
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim)) return null;

            return await _customerService.GetByUserIdAsync(int.Parse(userIdClaim));
        }

        private void PrepareTierMetadata(CustomerDto customer)
        {
            ViewBag.TierProgress = CalculateTierProgress(customer.TotalSpent, customer.Tier);
            ViewBag.CurrentTierName = customer.Tier.ToString();
            ViewBag.DisplayColor = GetTierHexColor(customer.Tier);
        }

        private int CalculateTierProgress(decimal totalSpent, CustomerTier tier)
        {
            decimal nextThreshold = tier switch
            {
                CustomerTier.Regular => 5000000m,
                CustomerTier.Silver => 10000000m,
                CustomerTier.Gold => 20000000m,
                CustomerTier.VIP => 50000000m,
                _ => totalSpent
            };
            if (tier == CustomerTier.Diamond) return 100;
            return (int)Math.Clamp((totalSpent / nextThreshold) * 100, 0, 100);
        }

        private string GetTierHexColor(CustomerTier tier)
        {
            return tier switch
            {
                CustomerTier.Diamond => "#00d4ff",
                CustomerTier.VIP => "#ff4d4d",
                CustomerTier.Gold => "#ffc107",
                CustomerTier.Silver => "#6c757d",
                _ => "#28a745"
            };
        }
    }
}