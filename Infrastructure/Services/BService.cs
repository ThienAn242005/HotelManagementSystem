using Application.DTOs;
using Application.Interfaces.IRepositories;
using Application.Interfaces.IServices;
using Domain.Entity;
using Domain.Enums;

namespace Infrastructure.Services
{
    public class BService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BService(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<List<BookingDto>> GetAllAsync()
        {
            var bookings = await _unitOfWork.Bookings.GetAllAsync();
            return bookings.Select(MapToDto).ToList();
        }

        public async Task<BookingDto?> GetByIdAsync(int id)
        {
            var b = await _unitOfWork.Bookings.GetByIdWithDetailsAsync(id);
            return b != null ? MapToDto(b) : null;
        }

        public async Task<int> AddAsync(BookingDto dto)
        {
            int finalCustomerId = dto.CustomerId;
            if (finalCustomerId == 0)
            {
                var newCustomer = new Customer
                {
                    FullName = dto.CustomerName ?? "Khách mới",
                    PhoneNumber = dto.CustomerPhone,
                    Email = dto.CustomerEmail,
                    Tier = CustomerTier.Regular,
                    CreatedAt = DateTime.Now
                };
                await _unitOfWork.Customers.AddAsync(newCustomer);
                await _unitOfWork.SaveChangesAsync();
                finalCustomerId = newCustomer.Id;
            }
            var customer = await _unitOfWork.Customers.GetByIdAsync(dto.CustomerId);
            var room = await _unitOfWork.Rooms.GetByIdAsync(dto.RoomId);

            var booking = new Booking
            {
                CustomerId = dto.CustomerId,
                RoomId = dto.RoomId,
                CheckinDate = dto.CheckinDate,
                CheckoutDate = dto.CheckoutDate,
                NumberOfGuest = dto.NumberOfGuest,
                Status = BookingStatus.Pending,
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.Bookings.AddAsync(booking);
            await _unitOfWork.SaveChangesAsync();

            int duration = Math.Max(1, (dto.CheckoutDate.Date - dto.CheckinDate.Date).Days);
            decimal totalRoomPrice = (room?.Price ?? 0) * duration;
            decimal depositRate = GetDepositRateByTier(customer?.Tier ?? CustomerTier.Regular);
            decimal amountToPayNow = totalRoomPrice * depositRate;

            var invoice = new Invoice
            {
                BookingId = booking.Id,
                TotalAmount = totalRoomPrice,
                AmountToPay = amountToPayNow,
                Type = InvoiceType.RoomDeposit,
                Status = PaymentStatus.Unpaid,
                IsPaid = false,
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.Invoices.AddAsync(invoice);

            if (amountToPayNow == 0)
            {
                booking.Status = BookingStatus.Confirmed;
                if (room != null) room.Status = RoomStatus.Booked;
                await _unitOfWork.Bookings.Update(booking);
            }

            await _unitOfWork.SaveChangesAsync();
            return booking.Id;
        }

        public async Task Update(BookingDto dto)
        {
            var existing = await _unitOfWork.Bookings.GetByIdAsync(dto.Id);
            if (existing == null) return;

            existing.CheckinDate = dto.CheckinDate;
            existing.CheckoutDate = dto.CheckoutDate;
            existing.NumberOfGuest = dto.NumberOfGuest;
            existing.Status = dto.Status;

            await _unitOfWork.Bookings.Update(existing);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<BookingDto>> AdvancedSearchAsync(BookingSearchDto dto)
        {
            var bookings = await _unitOfWork.Bookings.AdvancedSearchAsync(dto);
            return bookings.Select(MapToDto).ToList();
        }

        public async Task SoftDeleteAsync(int id)
        {
            await _unitOfWork.Bookings.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(int id)
        {
            await _unitOfWork.Bookings.HardDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<BookingDto>> GetByCustomerIdAsync(int customerId)
        {
            var bookings = await _unitOfWork.Bookings.GetByCustomerIdWithDetailsAsync(customerId);
            return bookings.Select(MapToDto).ToList();
        }

        public async Task<bool> CheckAvailabilityAsync(int roomId, DateTime checkIn, DateTime checkOut)
        {
            return await _unitOfWork.Bookings.IsRoomAvailable(roomId, checkIn, checkOut);
        }

        public async Task UpdateStatusAsync(int bookingId, BookingStatus newStatus)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
            if (booking == null) return;

            booking.Status = newStatus;
            var room = await _unitOfWork.Rooms.GetByIdAsync(booking.RoomId);

            if (room != null)
            {
                room.Status = newStatus switch
                {
                    BookingStatus.CheckedIn => RoomStatus.Occupied,
                    BookingStatus.CheckedOut => RoomStatus.Available,
                    BookingStatus.Cancelled => RoomStatus.Available,
                    BookingStatus.NoShow => RoomStatus.Available,
                    _ => room.Status
                };
            }

            await _unitOfWork.Bookings.Update(booking);
            await _unitOfWork.SaveChangesAsync();
        }

        private decimal GetDepositRateByTier(CustomerTier tier) => tier switch
        {
            CustomerTier.Diamond or CustomerTier.VIP => 0m,
            CustomerTier.Gold or CustomerTier.Silver => 0.5m,
            _ => 1.0m
        };

        private BookingDto MapToDto(Booking b)
        {
            int duration = Math.Max(1, (b.CheckoutDate.Date - b.CheckinDate.Date).Days);
            decimal roomTotal = duration * (b.Room?.Price ?? 0);
            decimal serviceSum = b.BookingServices?.Sum(bs => bs.Quantity * bs.Price) ?? 0;

            var unpaidInvoice = b.Invoices?.FirstOrDefault(i => !i.IsPaid);
            var targetInvoice = unpaidInvoice ?? b.Invoices?.OrderByDescending(i => i.CreatedAt).FirstOrDefault();

            return new BookingDto
            {
                Id = b.Id,
                CustomerId = b.CustomerId,
                CustomerName = b.Customer?.FullName ?? "Unknown",
                RoomNumber = b.Room?.RoomNumber ?? "N/A",
                RoomId = b.RoomId,
                CheckinDate = b.CheckinDate,
                CheckoutDate = b.CheckoutDate,
                Status = b.Status,
                TotalAmount = roomTotal + serviceSum,
                InvoiceId = targetInvoice?.Id ?? 0,
                IsPaid = targetInvoice?.IsPaid ?? false,
                HasUnpaidInvoice = unpaidInvoice != null,
                BookingServices = b.BookingServices?.Select(bs => new BookingServiceDto
                {
                    Id = bs.Id,
                    ServiceId = bs.ServiceId,
                    ServiceName = bs.Service?.ServiceName ?? "Dịch vụ",
                    Price = bs.Price,
                    Quantity = bs.Quantity
                }).ToList() ?? new List<BookingServiceDto>(),
                Invoice = targetInvoice == null ? null : new InvoiceDto
                {
                    Id = targetInvoice.Id,
                    IsPaid = targetInvoice.IsPaid,
                    TotalAmount = targetInvoice.TotalAmount,
                    AmountToPay = targetInvoice.AmountToPay,
                    Type = targetInvoice.Type
                }
            };
        }
        public async Task CheckInAsync(int bookingId)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
            if (booking == null || booking.Status != BookingStatus.Confirmed)
                throw new Exception("Booking không hợp lệ để check-in");

            booking.Status = BookingStatus.CheckedIn;

            var room = await _unitOfWork.Rooms.GetByIdAsync(booking.RoomId);
            room.Status = RoomStatus.Booked;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<int> CheckOutAsync(int bookingId)
        {
            var booking = await _unitOfWork.Bookings.GetByIdWithDetailsAsync(bookingId);
            if (booking == null)
                throw new Exception("Booking không tồn tại");

            // 1. Cập nhật trạng thái Booking và Phòng
            booking.Status = BookingStatus.CheckedOut;
            var room = await _unitOfWork.Rooms.GetByIdAsync(booking.RoomId);
            if (room != null) room.Status = RoomStatus.Available; // Giải phóng phòng

            // 2. Tìm hóa đơn chưa thanh toán (nếu có)
            var unpaidInvoice = booking.Invoices.FirstOrDefault(i => !i.IsPaid);

            // 3. Logic xử lý:
            if (unpaidInvoice != null)
            {
                // Trường hợp còn nợ tiền: Cập nhật và trả về ID hóa đơn để Staff thu tiền
                await _unitOfWork.Bookings.Update(booking);
                await _unitOfWork.SaveChangesAsync();
                return unpaidInvoice.Id;
            }
            else
            {
                // Trường hợp đã thanh toán đủ: Trả về 0 hoặc ID hóa đơn cuối cùng đã trả
                var lastPaidInvoice = booking.Invoices.OrderByDescending(i => i.CreatedAt).FirstOrDefault();
                await _unitOfWork.Bookings.Update(booking);
                await _unitOfWork.SaveChangesAsync();
                return lastPaidInvoice?.Id ?? 0;
            }
        }

    }
}