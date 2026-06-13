using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entity;
using Domain.Enums;

namespace Infrastructure.Services
{
    public class BSService : IBSService
    {
        private readonly IUnitOfWork _unitOfWork;

        public BSService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<BookingServiceDto>> GetAllAsync()
        {
            var list = await _unitOfWork.BookingsServices.GetAllAsync();
            return list.Select(MapToDto).ToList();
        }

        public async Task<BookingServiceDto?> GetByIdAsync(int id)
        {
            var bs = await _unitOfWork.BookingsServices.GetByIdAsync(id);
            return bs == null ? null : MapToDto(bs);
        }

        public async Task AddAsync(BookingServiceDto dto)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(dto.BookingId);
            if (booking == null || booking.Status != BookingStatus.CheckedIn)
                throw new Exception("Booking không tồn tại hoặc không còn hiệu lực");

            var service = await _unitOfWork.Services.GetByIdAsync(dto.ServiceId);
            if (service == null)
                throw new Exception("Dịch vụ không tồn tại");

            var entity = new BookingService
            {
                BookingId = dto.BookingId,
                ServiceId = dto.ServiceId,
                Quantity = dto.Quantity,
                Price = service.Price,
                IsDeleted = false
            };

            await _unitOfWork.BookingsServices.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();

            decimal fee = service.Price * dto.Quantity;
            await UpdateInvoiceAmount(dto.BookingId, fee);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(BookingServiceDto dto)
        {
            var existing = await _unitOfWork.BookingsServices.GetByIdAsync(dto.Id);
            if (existing == null) return;

            var service = await _unitOfWork.Services.GetByIdAsync(dto.ServiceId);
            if (service == null) return;

            decimal oldTotal = existing.Price * existing.Quantity;
            decimal newTotal = service.Price * dto.Quantity;
            decimal diff = newTotal - oldTotal;

            existing.ServiceId = dto.ServiceId;
            existing.Quantity = dto.Quantity;
            existing.Price = service.Price;

            await _unitOfWork.SaveChangesAsync();

            if (diff != 0)
            {
                await UpdateInvoiceAmount(existing.BookingId, diff);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task SoftDeleteAsync(int id)
        {
            var existing = await _unitOfWork.BookingsServices.GetByIdAsync(id);
            if (existing == null) return;

            decimal feeToRemove = existing.Price * existing.Quantity;

            await _unitOfWork.BookingsServices.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();

            await UpdateInvoiceAmount(existing.BookingId, -feeToRemove);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(int id)
        {
            var existing = await _unitOfWork.BookingsServices.GetByIdAsync(id);
            if (existing == null)
                throw new Exception($"BookingService {id} not found");

            decimal feeToRemove = existing.Price * existing.Quantity;

            await _unitOfWork.BookingsServices.HardDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync(); // 🔥 BẮT BUỘC

            await UpdateInvoiceAmount(existing.BookingId, -feeToRemove);
            await _unitOfWork.SaveChangesAsync(); // 🔥 BẮT BUỘC
        }


        private async Task UpdateInvoiceAmount(int bookingId, decimal amountDiff)
        {
            var invoices = await _unitOfWork.Invoices.GetInvoicesByBookingIdAsync(bookingId);
            var serviceInvoice = invoices.FirstOrDefault(
                i => !i.IsPaid && i.Type == InvoiceType.ExtraService
            );

            if (serviceInvoice == null && amountDiff > 0)
            {
                await _unitOfWork.Invoices.AddAsync(new Invoice
                {
                    BookingId = bookingId,
                    TotalAmount = amountDiff,
                    AmountToPay = amountDiff,
                    Type = InvoiceType.ExtraService,
                    Status = PaymentStatus.Unpaid,
                    IsPaid = false,
                    CreatedAt = DateTime.Now
                });
            }
            else if (serviceInvoice != null)
            {
                serviceInvoice.TotalAmount += amountDiff;
                serviceInvoice.AmountToPay += amountDiff;

                if (serviceInvoice.TotalAmount <= 0)
                {
                    await _unitOfWork.Invoices.HardDeleteAsync(serviceInvoice.Id);
                }
                else
                {
                    await _unitOfWork.Invoices.Update(serviceInvoice);
                }
            }
        }


        private static BookingServiceDto MapToDto(BookingService bs)
        {
            return new BookingServiceDto
            {
                Id = bs.Id,
                BookingId = bs.BookingId,
                ServiceId = bs.ServiceId,
                Quantity = bs.Quantity,
                ServiceName = bs.Service?.ServiceName,
                Price = bs.Price
            };
        }
    }
}
