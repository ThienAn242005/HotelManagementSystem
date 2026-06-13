using Application.DTOs;
using Application.Interfaces.IRepositories;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class StaffRepository : GenericRepository<Staff>, IStaffRepository
    {
        public StaffRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Staff?> GetLastStaffAsync()
        {
            return await _dbSet
                .OrderByDescending(s => s.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Staff>> SearchAsync(string keyword)
        {
            return await AdvancedSearchAsync(new StaffSearchDto { Keyword = keyword });
        }

        public async Task<List<Staff>> AdvancedSearchAsync(StaffSearchDto dto)
        {
            var query = _dbSet
                .Include(s => s.User)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Keyword))
            {
                var keyword = dto.Keyword.Trim();
                query = query.Where(s =>
                    s.FullName.Contains(keyword) ||
                    s.PhoneNumber.Contains(keyword) ||
                    (s.Email != null && s.Email.Contains(keyword)) ||
                    s.StaffCode.Contains(keyword));
            }

            if (dto.IsActive.HasValue)
                query = query.Where(s => s.IsActive == dto.IsActive.Value);

            if (dto.UserId.HasValue)
                query = query.Where(s => s.UserId == dto.UserId.Value);

            if (dto.JoinFrom.HasValue)
                query = query.Where(s => s.CreatedAt >= dto.JoinFrom.Value);

            if (dto.JoinTo.HasValue)
                query = query.Where(s => s.CreatedAt <= dto.JoinTo.Value);

            return await query.ToListAsync();
        }
    }
}