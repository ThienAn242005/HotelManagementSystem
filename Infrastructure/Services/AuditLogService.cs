using Application.Interfaces.IServices;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly AppDbContext _context;

        public AuditLogService(AppDbContext context)
        {
            _context = context;
        }

        // ✅ GHI LOG
        public async Task LogAsync(
            string action,
            string entity,
            string? username,
            string? ip,
            string? description = null)
        {
            var log = new AuditLog
            {
                Action = action,
                EntityName = entity,
                Username = username,
                IpAddress = ip,
                Description = description,
                CreatedAt = DateTime.UtcNow
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<AuditLog>> GetAllAsync(
            string? action = null,
            string? entity = null,
            string? username = null,
            DateTime? from = null,
            DateTime? to = null)
        {
            IQueryable<AuditLog> query = _context.AuditLogs.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(action))
            {
                query = query.Where(x =>
                    x.Action != null &&
                    x.Action.ToLower() == action.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(entity))
            {
                query = query.Where(x =>
                    x.EntityName != null &&
                    x.EntityName.ToLower() == entity.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                query = query.Where(x =>
                    x.Username != null &&
                    x.Username.Contains(username));
            }

            if (from.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= from.Value);
            }

            if (to.HasValue)
            {
                query = query.Where(x => x.CreatedAt <= to.Value);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .Take(500)
                .ToListAsync();
        }
        public async Task<AuditLog?> GetByIdAsync(int id)
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
