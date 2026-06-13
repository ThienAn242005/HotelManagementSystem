using Application.DTOs;
using Application.Interfaces.IRepositories;
using Domain.Entity;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class RoomRepository : GenericRepository<Room>, IRoomRepository
{
    public RoomRepository(AppDbContext context) : base(context)
    {
    }

    public override async Task<List<Room>> GetAllAsync()
        => await _dbSet
            .Include(r => r.Bookings)
                .ThenInclude(b => b.Customer)
            .AsNoTracking()
            .ToListAsync();

    public async Task<List<Room>> SearchAsync(string keyword)
        => await _dbSet
            .AsNoTracking()
            .Where(r => r.RoomNumber.Contains(keyword))
            .ToListAsync();

    public async Task<List<Room>> AdvancedSearchAsync(RoomSearchDto dto)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(dto.RoomNumber))
            query = query.Where(r => r.RoomNumber.Contains(dto.RoomNumber));

        if (dto.MinPrice.HasValue)
            query = query.Where(r => r.Price >= dto.MinPrice.Value);

        if (dto.MaxPrice.HasValue)
            query = query.Where(r => r.Price <= dto.MaxPrice.Value);

        if (dto.Capacity.HasValue)
            query = query.Where(r => r.Capacity >= dto.Capacity.Value);

        if (dto.RoomType.HasValue)
            query = query.Where(r => r.RoomType == dto.RoomType.Value);

        if (dto.FromDate.HasValue && dto.ToDate.HasValue)
        {
            var from = dto.FromDate.Value;
            var to = dto.ToDate.Value;
            query = query.Where(r =>
                !_context.Bookings.Any(b =>
                    b.RoomId == r.Id &&
                    b.Status == BookingStatus.Confirmed &&
                    b.CheckinDate < to &&
                    b.CheckoutDate > from));
        }

        return await query.ToListAsync();
    }

    public async Task<List<Room>> GetDeletedRoomsAsync(RoomSearchDto dto)
    {
        var query = _context.Rooms.IgnoreQueryFilters().Where(r => r.IsDeleted).AsQueryable();

        if (!string.IsNullOrEmpty(dto.Keyword))
        {
            query = query.Where(r => r.RoomNumber.Contains(dto.Keyword));
        }

        return await query.ToListAsync();
    }
    public async Task<Booking?> GetCurrentBookingByRoomIdAsync(int roomId)
    {
        var now = DateTime.Now;

        return await _context.Bookings
            .Where(b =>
                b.RoomId == roomId &&
                b.CheckinDate <= now &&
                b.CheckoutDate > now &&
                (b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.CheckedIn)
            )
            .OrderByDescending(b => b.CheckinDate)
            .FirstOrDefaultAsync();
    }
}