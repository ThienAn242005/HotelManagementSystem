using Domain.Entity;

namespace Application.Interfaces.IRepositories
{
    public interface IPasswordResetTokenRepository : IGenericRepository<PasswordResetToken>
    {
        Task<PasswordResetToken?> GetByTokenAndEmailAsync(string token, string email);
        Task<PasswordResetToken?> GetLatestByEmailAsync(string email);
    }
}