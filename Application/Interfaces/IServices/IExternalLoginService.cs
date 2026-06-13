using Domain.Entity;

namespace Application.Interfaces.IServices
{
    public interface IExternalLoginService
    {
        Task<User> LoginOrCreateAsync(
            string provider,
            string providerKey,
            string? email);
    }

}
