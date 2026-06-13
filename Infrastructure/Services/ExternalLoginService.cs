using Application.Interfaces.IServices;
using Domain.Entity;
using Domain.Enums;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class ExternalLoginService : IExternalLoginService
    {
        private readonly AppDbContext _context;

        public ExternalLoginService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> LoginOrCreateAsync(
            string provider,
            string providerKey,
            string? email)
        {
            var external = await _context.ExternalLogins
                .Include(x => x.User)
                .FirstOrDefaultAsync(x =>
                    x.Provider == provider &&
                    x.ProviderKey == providerKey);

            if (external != null)
            {
                return external.User;
            }

            User user;

            if (!string.IsNullOrWhiteSpace(email))
            {
                user = await _context.Users
                    .FirstOrDefaultAsync(x => x.Email == email);

                if (user != null)
                {
                    _context.ExternalLogins.Add(new ExternalLogin
                    {
                        UserId = user.Id,
                        Provider = provider,
                        ProviderKey = providerKey,
                        CreatedAt = DateTime.UtcNow
                    });

                    await _context.SaveChangesAsync();
                    return user;
                }
            }

            user = new User
            {
                Username = email ?? $"{provider}_{Guid.NewGuid():N}".Substring(0, 20),
                Email = email,
                Role = UserRole.Customer,
                IsActive = true,
                Password = Guid.NewGuid().ToString(),
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _context.ExternalLogins.Add(new ExternalLogin
            {
                UserId = user.Id,
                Provider = provider,
                ProviderKey = providerKey,
                CreatedAt = DateTime.UtcNow,
                Email = email,
            });

            await _context.SaveChangesAsync();

            return user;
        }
    }
}
