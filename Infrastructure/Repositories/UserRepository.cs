using Application.DTOs;
using Application.Interfaces.IRepositories;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _dbSet
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<List<User>> SearchAsync(string keyword)
        {
            return await AdvancedSearchAsync(new UserSearchDto { Keyword = keyword });
        }

        public async Task<List<User>> AdvancedSearchAsync(UserSearchDto dto)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Keyword))
            {
                var keyword = dto.Keyword.Trim();
                query = query.Where(u => u.Username.Contains(keyword));
            }

            if (dto.Role.HasValue)
            {
                query = query.Where(u => u.Role == dto.Role.Value);
            }

            return await query.ToListAsync();
        }
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}