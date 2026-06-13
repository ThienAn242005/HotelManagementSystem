using Application.DTOs;
using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface IStaffRepository : IGenericRepository<Staff>
    {
        Task<List<Staff>> AdvancedSearchAsync(StaffSearchDto dto);
    }
}