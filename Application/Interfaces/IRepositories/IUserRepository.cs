using Application.DTOs;
using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByUsernameAsync(string username);

        Task<List<User>> AdvancedSearchAsync(UserSearchDto dto);
        Task<User?> GetByEmailAsync(string email);
    }
}