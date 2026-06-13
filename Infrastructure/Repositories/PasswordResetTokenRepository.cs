using Application.Interfaces.IRepositories;
using Domain.Entity;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class PasswordResetTokenRepository : GenericRepository<PasswordResetToken>, IPasswordResetTokenRepository
    {
        public PasswordResetTokenRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<PasswordResetToken?> GetByTokenAndEmailAsync(string token, string email)
        {
            return await _dbSet.FirstOrDefaultAsync(t => t.Token == token && t.Email == email);
        }

        public async Task<PasswordResetToken?> GetLatestByEmailAsync(string email)
        {
            return await _dbSet
                .Where(t => t.Email == email)
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<PasswordResetToken?> GetValidTokenAsync(string email, string token)
        {
            return await _dbSet
                .FirstOrDefaultAsync(t => t.Email == email
                                     && t.Token == token
                                     && !t.IsUsed
                                     && t.ExpiryTime > DateTime.Now);
        }
    }
}