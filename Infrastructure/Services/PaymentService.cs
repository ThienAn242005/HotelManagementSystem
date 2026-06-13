using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entity;
using Domain.Enums;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        private readonly IVnPayService _vnPayService;

        public PaymentService(IUnitOfWork unitOfWork, IConfiguration config, IVnPayService vnPayService)
        {
            _unitOfWork = unitOfWork;
            _config = config;
            _vnPayService = vnPayService;
        }

        public async Task AddAsync(PaymentDto dto)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(dto.InvoiceId);
            if (invoice == null) return;

            var payment = new Payment
            {
                InvoiceId = dto.InvoiceId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod ?? "Cash",
                TransactionId = dto.TransactionId ?? $"CASH-{DateTime.Now.Ticks}",
                PaymentDate = DateTime.Now,
                IsSuccess = true,
                OrderInfo = $"Thanh toán hóa đơn #{dto.InvoiceId}"
            };

            await _unitOfWork.Payments.AddAsync(payment);

            invoice.IsPaid = true;
            invoice.Status = PaymentStatus.Completed;
            invoice.PaidDate = DateTime.Now;
            await _unitOfWork.Invoices.Update(invoice);

            var booking = await _unitOfWork.Bookings.GetByIdAsync(invoice.BookingId);
            if (booking != null)
            {
                booking.Status = BookingStatus.Confirmed;
                var room = await _unitOfWork.Rooms.GetByIdAsync(booking.RoomId);
                if (room != null) room.Status = RoomStatus.Booked;
                await _unitOfWork.Bookings.Update(booking);
            }

            await _unitOfWork.SaveChangesAsync();

            if (booking != null)
            {
                await UpdateCustomerTier(booking.CustomerId);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<bool> ProcessVnPayReturn(Dictionary<string, string> vnpayData)
        {
            foreach (var entry in vnpayData.Where(e => !string.IsNullOrEmpty(e.Value)))
            {
                _vnPayService.AddResponseData(entry.Key, entry.Value);
            }

            if (!_vnPayService.ValidateSignature(vnpayData["vnp_SecureHash"], _config["VNPay:HashSecret"]))
                return false;

            int invoiceId = int.Parse(vnpayData["vnp_TxnRef"]);
            bool isSuccess = vnpayData["vnp_ResponseCode"] == "00";

            var payment = new Payment
            {
                InvoiceId = invoiceId,
                Amount = decimal.Parse(vnpayData["vnp_Amount"]) / 100,
                TransactionId = vnpayData["vnp_TransactionNo"],
                PaymentDate = DateTime.Now,
                IsSuccess = isSuccess,
                PaymentMethod = "VNPay",
                OrderInfo = vnpayData["vnp_OrderInfo"]
            };

            await _unitOfWork.Payments.AddAsync(payment);

            if (isSuccess)
            {
                var invoice = await _unitOfWork.Invoices.GetByIdAsync(invoiceId);
                if (invoice != null)
                {
                    invoice.IsPaid = true;
                    invoice.Status = PaymentStatus.Completed;
                    invoice.PaidDate = DateTime.Now;
                    await _unitOfWork.Invoices.Update(invoice);

                    var booking = await _unitOfWork.Bookings.GetByIdAsync(invoice.BookingId);
                    if (booking != null)
                    {
                        booking.Status = BookingStatus.Confirmed;
                        var room = await _unitOfWork.Rooms.GetByIdAsync(booking.RoomId);
                        if (room != null) room.Status = RoomStatus.Booked;
                        await _unitOfWork.Bookings.Update(booking);
                    }

                 
                    await _unitOfWork.SaveChangesAsync();

                    if (booking != null)
                    {
                        await UpdateCustomerTier(booking.CustomerId);
                        await _unitOfWork.SaveChangesAsync();
                    }
                    return true;
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return isSuccess;
        }

        private async Task UpdateCustomerTier(int customerId)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(customerId);
            if (customer == null) return;

            decimal totalSpent = await _unitOfWork.Invoices.GetTotalSpentByCustomerIdAsync(customerId);
            customer.TotalSpent = totalSpent;

            customer.Tier = totalSpent switch
            {
                >= 50000000 => CustomerTier.Diamond,
                >= 20000000 => CustomerTier.VIP,
                >= 10000000 => CustomerTier.Gold,
                >= 5000000 => CustomerTier.Silver,
                _ => CustomerTier.Regular
            };

            await _unitOfWork.Customers.Update(customer);
        }

        public async Task<List<PaymentDto>> GetAllAsync()
        {
            var payments = await _unitOfWork.Payments.GetAllAsync();
            return payments.Select(MapToDto).ToList();
        }

        public async Task<string> CreateVnPayPaymentUrl(int invoiceId, string ipAddress)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(invoiceId);
            if (invoice == null) throw new Exception("Không tìm thấy hóa đơn.");
            long vnpayAmount = (long)(invoice.AmountToPay * 100);
            _vnPayService.AddRequestData("vnp_Version", "2.1.0");
            _vnPayService.AddRequestData("vnp_Command", "pay");
            _vnPayService.AddRequestData("vnp_TmnCode", _config["VNPay:TmnCode"]);
            _vnPayService.AddRequestData("vnp_Amount", vnpayAmount.ToString());
            _vnPayService.AddRequestData("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
            _vnPayService.AddRequestData("vnp_CurrCode", "VND");
            _vnPayService.AddRequestData("vnp_IpAddr", ipAddress);
            _vnPayService.AddRequestData("vnp_Locale", "vn");
            _vnPayService.AddRequestData("vnp_OrderInfo", $"Thanh toan hoa don: {invoice.Id}");
            _vnPayService.AddRequestData("vnp_OrderType", "other");
            _vnPayService.AddRequestData("vnp_ReturnUrl", _config["VNPay:ReturnUrl"]);
            _vnPayService.AddRequestData("vnp_TxnRef", invoice.Id.ToString());
            return _vnPayService.CreateRequestUrl(_config["VNPay:BaseUrl"], _config["VNPay:HashSecret"]);
        }

        public async Task<List<PaymentDto>> GetPaymentsByInvoiceIdAsync(int invoiceId)
        {
            var payments = await _unitOfWork.Payments.GetByInvoiceIdAsync(invoiceId);
            return payments.Select(MapToDto).ToList();
        }

        private PaymentDto MapToDto(Payment p) => new PaymentDto
        {
            Id = p.Id,
            InvoiceId = p.InvoiceId,
            Amount = p.Amount,
            TransactionId = p.TransactionId,
            PaymentDate = p.PaymentDate,
            IsSuccess = p.IsSuccess,
            PaymentMethod = p.PaymentMethod
        };
    }
}