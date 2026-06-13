using Application.Interfaces.IRepositories;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class BookingServiceRepository : GenericRepository<BookingService>, IBookingServiceRepository
    {
        public BookingServiceRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<List<BookingService>> GetAllAsync()
        {
            return await _dbSet
                .Include(bs => bs.Service)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<BookingService>> GetByBookingIdAsync(int bookingId)
        {
            return await _dbSet
                .Include(bs => bs.Service)
                .Where(bs => bs.BookingId == bookingId)
                .ToListAsync();
        }
    }
}