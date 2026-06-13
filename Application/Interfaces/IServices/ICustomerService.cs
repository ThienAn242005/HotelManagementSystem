using Application.DTOs;

namespace Application.Interfaces.IServices
{
    public interface ICustomerService
    {
        Task<List<CustomerDto>> GetAllAsync();
        Task<CustomerDto?> GetByIdAsync(int id);
        Task <CustomerDto>AddAsync(CustomerDto customer);
        Task Update(CustomerDto customer);
        Task<List<CustomerDto>> AdvancedSearchAsync(CustomerSearchDto dto);
        Task SoftDeleteAsync(int id);
        Task HardDeleteAsync(int id);
        Task<CustomerDto?> GetByEmailAsync(string email);
        Task<CustomerDto?> GetByUserIdAsync(int userId);

    }
}
