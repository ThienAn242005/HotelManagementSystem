using Application.DTOs;

namespace Application.Interfaces.IServices
{
    public interface IBSService
    {
        Task<List<BookingServiceDto>> GetAllAsync();
        Task<BookingServiceDto?> GetByIdAsync(int id);
        Task AddAsync(BookingServiceDto dto);
        Task Update(BookingServiceDto dto);
        Task SoftDeleteAsync(int id);
        Task HardDeleteAsync(int id);
    }
}
