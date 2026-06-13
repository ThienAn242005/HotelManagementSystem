using Domain.Entity;

namespace Application.Interfaces.IServices
{
    public interface IAuditLogService
    {
        Task LogAsync(
            string action,
            string entity,
            string? username,
            string? ip,
            string? description = null);
        Task<IEnumerable<AuditLog>> GetAllAsync(
            string? action = null,
            string? entity = null,
            string? username = null,
            DateTime? from = null,
            DateTime? to = null);
        Task<AuditLog?> GetByIdAsync(int id);
    }
}
