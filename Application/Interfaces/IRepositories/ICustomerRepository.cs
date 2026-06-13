using Application.DTOs;
using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<List<Customer>> AdvancedSearchAsync(CustomerSearchDto dto);

        Task<Customer?> GetByEmailAsync(string email);
        Task<Customer?> GetByUserIdAsync(int userId);
    }
}