using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IServices
{
    public interface IStaffService
    {
        Task<List<StaffDto>> GetAllAsync();
        Task<StaffDto?> GetByIdAsync(int id);
        Task AddAsync(StaffDto dto);
        Task Update(StaffDto dto);
        Task<List<StaffDto>> AdvancedSearchAsync(StaffSearchDto dto);
        Task SoftDeleteAsync(int id);
        Task HardDeleteAsync(int id);
    }
}
