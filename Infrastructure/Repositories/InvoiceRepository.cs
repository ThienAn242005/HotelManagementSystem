using Application.DTOs;
using Application.Interfaces.IRepositories;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class InvoiceRepository : GenericRepository<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<List<Invoice>> GetAllAsync()
        {
            return await _dbSet
                .Include(i => i.Booking)
                    .ThenInclude(b => b.Customer)
                .Include(i => i.Booking)
                    .ThenInclude(b => b.Room)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Invoice>> GetInvoicesByBookingIdAsync(int bookingId)
        {
            return await _dbSet
                .Where(i => i.BookingId == bookingId)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalSpentByCustomerIdAsync(int customerId)
        {
            return await _dbSet
                .Where(i => i.Booking.CustomerId == customerId && i.IsPaid)
                .SumAsync(i => i.AmountToPay);
        }

        public async Task<Invoice?> GetByBookingIdAsync(int bookingId)
        {
            return await _dbSet
                .Include(i => i.Staff)
                .Include(i => i.Booking)
                    .ThenInclude(b => b.Customer)
                .Include(i => i.Booking)
                    .ThenInclude(b => b.Room)
                .FirstOrDefaultAsync(i => i.BookingId == bookingId);
        }

        public async Task<List<Invoice>> AdvancedSearchAsync(InvoiceSearchDto dto)
        {
            var query = _dbSet
                .Include(i => i.Booking)
                    .ThenInclude(b => b.Customer)
                .Include(i => i.Booking)
                    .ThenInclude(b => b.Room)
                .Include(i => i.Staff)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Keyword))
            {
                string keyword = dto.Keyword.Trim();
                query = query.Where(i =>
                    (i.Booking.Customer != null && i.Booking.Customer.FullName.Contains(keyword)) ||
                    (i.Booking.Customer != null && i.Booking.Customer.PhoneNumber.Contains(keyword)) ||
                    i.Id.ToString().Contains(keyword));
            }

            if (dto.IsPaid.HasValue)
                query = query.Where(i => i.IsPaid == dto.IsPaid.Value);

            if (dto.MaxAmount.HasValue)
                query = query.Where(i => i.TotalAmount <= dto.MaxAmount.Value);

            if (dto.MinAmount.HasValue)
                query = query.Where(i => i.TotalAmount >= dto.MinAmount.Value);

            if (dto.FromDate.HasValue)
                query = query.Where(i => i.CreatedAt >= dto.FromDate.Value);

            if (dto.ToDate.HasValue)
                query = query.Where(i => i.CreatedAt <= dto.ToDate.Value);

            return await query.ToListAsync();
        }
    }
}