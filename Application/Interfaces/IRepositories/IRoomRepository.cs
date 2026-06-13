using Application.DTOs;
using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface IRoomRepository : IGenericRepository<Room>
    { 
        Task<List<Room>> AdvancedSearchAsync(RoomSearchDto dto);

        Task<List<Room>> GetDeletedRoomsAsync(RoomSearchDto dto);
        Task<Booking?> GetCurrentBookingByRoomIdAsync(int roomId);
    }
}