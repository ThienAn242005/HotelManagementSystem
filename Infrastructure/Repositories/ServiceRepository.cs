using Application.DTOs;
using Application.Interfaces.IRepositories;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ServiceRepository : GenericRepository<HService>, IServiceRepository
    {
        public ServiceRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<HService?> GetLastServiceAsync()
        {
            return await _dbSet
                .OrderByDescending(u => u.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<HService>> AdvancedSearchAsync(ServiceSearchDto dto)
        {
            var query = _dbSet.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Keyword))
            {
                var keyword = dto.Keyword.Trim();
                query = query.Where(s => s.ServiceName.Contains(keyword));
            }

            if (dto.MinPrice.HasValue)
                query = query.Where(s => s.Price >= dto.MinPrice.Value);

            if (dto.MaxPrice.HasValue)
                query = query.Where(s => s.Price <= dto.MaxPrice.Value);

            if (dto.IsActive.HasValue)
                query = query.Where(s => s.IsActive == dto.IsActive.Value);

            return await query.ToListAsync();
        }
    }
}