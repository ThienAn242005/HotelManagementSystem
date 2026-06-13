using Application.DTOs;
using Domain.Entity;
using Domain.Enums;

namespace Application.Interfaces.IServices
{
    public interface IBookingService
    {
        Task<List<BookingDto>> GetAllAsync();
        Task<BookingDto?> GetByIdAsync(int id);

        Task<int> AddAsync(BookingDto dto);

        Task Update(BookingDto dto);
        Task<List<BookingDto>> AdvancedSearchAsync(BookingSearchDto dto);
        Task SoftDeleteAsync(int id);
        Task HardDeleteAsync(int id);
        Task<List<BookingDto>> GetByCustomerIdAsync(int customerId);
        Task<bool> CheckAvailabilityAsync(int roomId, DateTime checkIn, DateTime checkOut);
        Task UpdateStatusAsync(int bookingId, BookingStatus newStatus);
        Task CheckInAsync(int bookingId);
        Task<int> CheckOutAsync(int bookingId);
    }
}