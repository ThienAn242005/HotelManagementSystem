using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entity;
using Domain.Enums;
    
namespace Infrastructure.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InvoiceService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<List<InvoiceDto>> GetAllAsync()
        {
            var invoices = await _unitOfWork.Invoices.GetAllAsync();
            return invoices.Select(MapToDto).ToList();
        }

        public async Task AddAsync(InvoiceDto dto)
        {
            await _unitOfWork.Invoices.AddAsync(new Invoice
            {
                BookingId = dto.BookingId,
                TotalAmount = dto.TotalAmount,
                AmountToPay = dto.AmountToPay,
                Type = dto.Type,
                Status = dto.Status,
                IsPaid = dto.IsPaid,
                PaidDate = dto.PaidDate,
                CreatedAt = DateTime.Now
            });
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task AddBookingServiceToInvoiceAsync(BookingServiceDto dto)
        {
            var service = await _unitOfWork.Services.GetByIdAsync(dto.ServiceId);
            if (service == null) return;

            await _unitOfWork.BookingsServices.AddAsync(new BookingService
            {
                BookingId = dto.BookingId,
                ServiceId = dto.ServiceId,
                Quantity = dto.Quantity,
                IsDeleted = false
            });

            var invoices = await _unitOfWork.Invoices.GetInvoicesByBookingIdAsync(dto.BookingId);
            var unpaidServiceInvoice = invoices.FirstOrDefault(i => !i.IsPaid && i.Type == InvoiceType.ExtraService);

            decimal fee = service.Price * dto.Quantity;

            if (unpaidServiceInvoice == null)
            {
                await _unitOfWork.Invoices.AddAsync(new Invoice
                {
                    BookingId = dto.BookingId,
                    TotalAmount = fee,
                    AmountToPay = fee,
                    Type = InvoiceType.ExtraService,
                    Status = PaymentStatus.Unpaid,
                    IsPaid = false,
                    CreatedAt = DateTime.Now,
                });
            }
            else
            {
                unpaidServiceInvoice.TotalAmount += fee;
                unpaidServiceInvoice.AmountToPay += fee;
                await _unitOfWork.Invoices.Update(unpaidServiceInvoice);
            }

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(InvoiceDto dto)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(dto.Id);
            if (invoice == null) return;

            invoice.BookingId = dto.BookingId;
            invoice.TotalAmount = dto.TotalAmount;
            invoice.AmountToPay = dto.AmountToPay;
            invoice.Type = dto.Type;
            invoice.Status = dto.Status;
            invoice.IsPaid = dto.IsPaid;
            invoice.PaidDate = dto.PaidDate;

            await _unitOfWork.Invoices.Update(invoice);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<InvoiceDto?> GetByIdAsync(int id)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(id);
            return invoice != null ? MapToDto(invoice) : null;
        }

        public async Task<List<InvoiceDto>> GetInvoicesByBookingIdAsync(int bookingId)
        {
            var invoices = await _unitOfWork.Invoices.GetInvoicesByBookingIdAsync(bookingId);
            return invoices.Select(MapToDto).ToList();
        }

        public async Task SoftDeleteAsync(int id)
        {
            await _unitOfWork.Invoices.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(int id)
        {
            await _unitOfWork.Invoices.HardDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<InvoiceDto>> AdvancedSearchAsync(InvoiceSearchDto dto)
        {
            var invoices = await _unitOfWork.Invoices.AdvancedSearchAsync(dto);
            return invoices.Select(MapToDto).ToList();
        }

        public async Task MarkAsPaidAsync(int invoiceId)
        {
            var invoice = await _unitOfWork.Invoices.GetByIdAsync(invoiceId);
            if (invoice == null) return;

            var payment = new Payment
            {
                InvoiceId = invoice.Id,
                Amount = invoice.AmountToPay,
                PaymentMethod = "Cash",
                TransactionId = $"CASH-{DateTime.Now.Ticks}",
                PaymentDate = DateTime.Now,
                IsSuccess = true,
                OrderInfo = $"Invoice #{invoice.Id} ({invoice.Type})"
            };

            await _unitOfWork.Payments.AddAsync(payment);

            invoice.IsPaid = true;
            invoice.Status = PaymentStatus.Completed;
            invoice.PaidDate = DateTime.Now;
            await _unitOfWork.Invoices.Update(invoice);

            var booking = await _unitOfWork.Bookings.GetByIdAsync(invoice.BookingId);
            if (booking != null)
            {
                booking.Status = BookingStatus.CheckedOut;
                await _unitOfWork.Bookings.Update(booking);

                var room = await _unitOfWork.Rooms.GetByIdAsync(booking.RoomId);
                if (room != null)
                {
                    room.Status = RoomStatus.Available;
                    await _unitOfWork.Rooms.Update(room);
                }

                await UpdateCustomerTier(booking.CustomerId);
            }

            await _unitOfWork.SaveChangesAsync();
        }



        public async Task<int> CreateInvoiceFromBookingAsync(int bookingId)
        {
            var booking = await _unitOfWork.Bookings.GetByIdWithDetailsAsync(bookingId);
            if (booking == null) throw new Exception("Booking not found");

            int days = (booking.CheckoutDate.Date - booking.CheckinDate.Date).Days;
            days = days <= 0 ? 1 : days;

            decimal totalAmount = (booking.Room?.Price ?? 0) * days;
            decimal discount = GetDiscountByTier(booking.Customer?.Tier ?? CustomerTier.Regular);
            decimal amountToPay = totalAmount * (1 - discount);

            var invoice = new Invoice
            {
                BookingId = bookingId,
                TotalAmount = totalAmount,
                AmountToPay = amountToPay,
                Type = InvoiceType.FinalPayment,
                Status = PaymentStatus.Unpaid,
                IsPaid = false,
                CreatedAt = DateTime.Now,
                Note = discount > 0 ? $"Discount {discount * 100}%" : string.Empty
            };

            await _unitOfWork.Invoices.AddAsync(invoice);
            await _unitOfWork.SaveChangesAsync();
            return invoice.Id;
        }

        private decimal GetDiscountByTier(CustomerTier tier)
        {
            return tier switch
            {
                CustomerTier.Diamond => 0.20m,
                CustomerTier.VIP => 0.15m,
                CustomerTier.Gold => 0.10m,
                CustomerTier.Silver => 0.05m,
                _ => 0m
            };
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

        private static InvoiceDto MapToDto(Invoice i) => new InvoiceDto
        {
            Id = i.Id,
            BookingId = i.BookingId,
            CheckInDate = i.Booking?.CheckinDate ?? DateTime.MinValue,
            CheckOutDate = i.Booking?.CheckoutDate ?? DateTime.MinValue,
            CustomerName = i.Booking?.Customer?.FullName ?? "N/A",
            RoomNumber = i.Booking?.Room?.RoomNumber ?? "N/A",
            StaffName = i.Staff?.FullName ?? "N/A",
            TotalAmount = i.TotalAmount,
            AmountToPay = i.AmountToPay,
            Type = i.Type,
            Status = i.Status,
            IsPaid = i.IsPaid,
            PaidDate = i.PaidDate,
            CreatedAt = i.CreatedAt,
            Note = i.Note
        };
    }
}