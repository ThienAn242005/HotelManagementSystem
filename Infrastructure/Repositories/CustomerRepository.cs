using Application.DTOs;
using Application.Interfaces.IRepositories;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
        public CustomerRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Customer?> GetByUserIdAsync(int userId)
        {
            // Thêm Include để lấy được thông tin IsFirstLogin từ bảng User
            return await _dbSet
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<Customer?> GetLastCustomerAsync()
        {
            return await _dbSet
                .Include(c => c.User)
                .OrderByDescending(c => c.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<Customer?> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Email == email);
        }

        public async Task<List<Customer>> AdvancedSearchAsync(CustomerSearchDto dto)
        {
            // Thêm Include nếu bạn muốn hiển thị trạng thái IsFirstLogin trong danh sách tìm kiếm
            var query = _dbSet.Include(c => c.User).AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Keyword))
            {
                var keyword = dto.Keyword.Trim();
                query = query.Where(c =>
                    c.FullName.Contains(keyword) ||
                    c.PhoneNumber.Contains(keyword) ||
                    c.IdentityNumber.Contains(keyword) ||
                    (c.Email != null && c.Email.Contains(keyword)));
            }

            if (!string.IsNullOrWhiteSpace(dto.Nationality))
                query = query.Where(c => c.Nationality == dto.Nationality);

            if (dto.JoinedFrom.HasValue)
                query = query.Where(c => c.CreatedAt >= dto.JoinedFrom.Value);

            if (dto.JoinedTo.HasValue)
                query = query.Where(c => c.CreatedAt <= dto.JoinedTo.Value);

            return await query.ToListAsync();
        }
    }
}