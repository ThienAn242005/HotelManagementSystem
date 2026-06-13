using Application.DTOs;

namespace Application.Interfaces.IServices
{
    public interface IUserService
    {
        Task<int> AddAndGetIdAsync(UserDto dto);
        Task AddAsync(UserDto dto);
        Task<UserDto?> LoginAsync(string username, string password);
        Task<UserDto?> GetByEmailAsync(string email);
        Task<UserDto?> GetByIdAsync(int id);
        Task<string> GeneratePasswordResetTokenAsync(int userId);
        Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
        Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
        Task<bool> ResetPasswordAsync(int userId);
        Task<List<UserDto>> GetAllAsync();
        Task Update(UserDto dto);
        Task SoftDeleteAsync(int id);
        Task<bool> VerifyResetTokenAsync(string email, string token);
        Task<List<UserDto>> AdvancedSearchAsync(UserSearchDto dto);
    }
}