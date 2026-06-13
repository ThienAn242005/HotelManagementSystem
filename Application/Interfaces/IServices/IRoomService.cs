using Application.DTOs;
using Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IServices
{
    public interface IRoomService
    {
        Task<List<RoomDto>> GetAllAsync();
        Task<RoomDto?> GetByIdAsync(int id);
        Task AddAsync(RoomDto dto);
        Task Update(RoomDto dto);
        Task<List<RoomDto>> AdvancedSearchAsync(RoomSearchDto dto);
        Task SoftDeleteAsync(int id);
        Task HardDeleteAsync(int id);
        Task<List<RoomDto>> GetDeletedRoomsAsync(RoomSearchDto dto);
        Task RestoreAsync(int id);
        Task UpdateStatusAsync(int id, string newStatus);
    }
}
