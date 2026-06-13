using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class BannerService : IBannerService
    {
        private readonly AppDbContext _context;

        public BannerService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<BannerDto>> GetActiveBannersAsync()
        {
            return await _context.Banners
                .Where(b => b.IsActive)
                .OrderBy(b => b.Position)
                .Select(b => new BannerDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Subtitle = b.Subtitle,
                    Image = b.Image,
                    Position = b.Position,
                    IsActive = b.IsActive
                })
                .ToListAsync();
        }

        public async Task<List<BannerDto>> GetAllAsync()
        {
            return await _context.Banners
                .OrderBy(b => b.Position)
                .Select(b => new BannerDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Subtitle = b.Subtitle,
                    Image = b.Image,
                    Position = b.Position,
                    IsActive = b.IsActive
                })
                .ToListAsync();
        }

        public async Task<BannerDto?> GetByIdAsync(int id)
        {
            return await _context.Banners
                .Where(b => b.Id == id)
                .Select(b => new BannerDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Subtitle = b.Subtitle,
                    Image = b.Image,
                    Position = b.Position,
                    IsActive = b.IsActive
                })
                .FirstOrDefaultAsync();
        }

        public async Task CreateAsync(BannerDto dto)
        {
            var banner = new Banner
            {
                Title = dto.Title,
                Subtitle = dto.Subtitle,
                Image = dto.Image,
                Position = dto.Position,
                IsActive = dto.IsActive
            };

            _context.Banners.Add(banner);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(BannerDto dto)
        {
            var banner = await _context.Banners.FindAsync(dto.Id);
            if (banner == null) return;

            banner.Title = dto.Title;
            banner.Subtitle = dto.Subtitle;
            banner.Image = dto.Image;
            banner.Position = dto.Position;
            banner.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null) return;

            _context.Banners.Remove(banner);
            await _context.SaveChangesAsync();
        }

        public async Task ToggleStatusAsync(int id)
        {
            var banner = await _context.Banners.FindAsync(id);
            if (banner == null) return;

            banner.IsActive = !banner.IsActive;
            await _context.SaveChangesAsync();
        }
    }
}
