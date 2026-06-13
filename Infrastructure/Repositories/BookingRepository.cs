using Application.DTOs;
using Application.Interfaces.IRepositories;
using Domain.Entity;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        public BookingRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<List<Booking>> GetAllAsync()
        {
            return await _dbSet
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Booking>> GetByCustomerIdAsync(int customerId)
        {
            return await _dbSet
                .Include(b => b.Room)
                .Include(b => b.BookingServices)
                    .ThenInclude(bs => bs.Service)
                .Where(b => b.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<List<Booking>> GetByCustomerIdWithDetailsAsync(int customerId)
        {
            return await _dbSet
                .Include(b => b.Room)
                .Include(b => b.Customer)
                .Include(b => b.Invoices)
                .Include(b => b.BookingServices)
                    .ThenInclude(bs => bs.Service)
                .Where(b => b.CustomerId == customerId)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();
        }

        public async Task<Booking?> GetByIdWithDetailsAsync(int id)
        {
            return await _dbSet
                .Include(b => b.Room)
                .Include(b => b.Customer)
                .Include(b => b.Invoices)
                .Include(b => b.BookingServices)
                    .ThenInclude(bs => bs.Service)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Booking>> AdvancedSearchAsync(BookingSearchDto dto)
        {
            var query = _dbSet
                .Include(b => b.Customer)
                .Include(b => b.Room)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(dto.Keyword))
            {
                query = query.Where(b =>
                    (b.Customer != null && b.Customer.FullName.Contains(dto.Keyword)) ||
                    (b.Customer != null && b.Customer.PhoneNumber.Contains(dto.Keyword)) ||
                    b.Id.ToString().Contains(dto.Keyword));
            }

            if (dto.Status.HasValue)
                query = query.Where(b => b.Status == dto.Status.Value);

            if (dto.RoomId.HasValue)
                query = query.Where(b => b.RoomId == dto.RoomId.Value);

            if (dto.FromDate.HasValue)
                query = query.Where(b => b.CheckinDate.Date == dto.FromDate.Value.Date);

            if (dto.ToDate.HasValue)
                query = query.Where(b => b.CheckoutDate.Date == dto.ToDate.Value.Date);

            return await query.ToListAsync();
        }

        public async Task<bool> IsRoomAvailable(int roomId, DateTime checkIn, DateTime checkOut)
        {
            return !await _dbSet.AnyAsync(b =>
                b.RoomId == roomId &&
                b.Status != BookingStatus.Cancelled &&
                ((checkIn >= b.CheckinDate && checkIn < b.CheckoutDate) ||
                 (checkOut > b.CheckinDate && checkOut <= b.CheckoutDate) ||
                 (checkIn <= b.CheckinDate && checkOut >= b.CheckoutDate)));
        }

    }
}