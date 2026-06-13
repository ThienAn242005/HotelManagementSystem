using Application.DTOs;
using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        Task<List<Booking>> AdvancedSearchAsync(BookingSearchDto dto);
        Task<bool> IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut);
        Task<Booking?> GetByIdWithDetailsAsync(int id);
        Task<List<Booking>> GetByCustomerIdAsync(int customerId);
        Task<List<Booking>> GetByCustomerIdWithDetailsAsync(int customerId);
    }
}