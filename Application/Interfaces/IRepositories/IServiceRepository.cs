using Application.DTOs;
using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface IServiceRepository : IGenericRepository<HService>
    {
        Task<List<HService>> AdvancedSearchAsync(ServiceSearchDto dto);
    }
}