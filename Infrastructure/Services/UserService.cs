using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entity;

namespace Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;
        private const string DEFAULT_PASSWORD = "123456";

        public UserService(IUnitOfWork unitOfWork, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }

        public async Task<int> AddAndGetIdAsync(UserDto dto)
        {
            var user = new User
            {
                Username = dto.Username,
                Password = BCrypt.Net.BCrypt.HashPassword(
                    string.IsNullOrWhiteSpace(dto.Password) ? "Default@123" : dto.Password),
                Email = dto.Email,
                Role = dto.Role,
                IsActive = true,
                IsFirstLogin = true,
                CreatedAt = DateTime.Now
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
            await _emailService.SendWelcomeEmailAsync(user.Email, user.Username);

            return user.Id;
        }

        public async Task AddAsync(UserDto dto)
        {
            await AddAndGetIdAsync(dto);
        }

        public async Task<UserDto?> LoginAsync(string username, string password)
        {
            var user = await _unitOfWork.Users.GetByUsernameAsync(username);
            if (user == null || !user.IsActive) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.Password)) return null;

            return MapToDto(user);
        }

        public async Task<UserDto?> GetByEmailAsync(string email)
        {
            var user = await _unitOfWork.Users.GetByEmailAsync(email);
            return user == null ? null : MapToDto(user);
        }

        public async Task<string> GeneratePasswordResetTokenAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return string.Empty;

            var otp = GenerateOtp();

            var resetToken = new PasswordResetToken
            {
                Email = user.Email,
                Token = otp,
                ExpiryTime = DateTime.Now.AddMinutes(15),
                CreatedAt = DateTime.Now,
                IsUsed = false
            };

            await _unitOfWork.PasswordResetTokens.AddAsync(resetToken);
            await _unitOfWork.SaveChangesAsync();
            await _emailService.SendPasswordResetEmailAsync(user.Email, otp);

            return otp;
        }


        public async Task<bool> VerifyResetTokenAsync(string email, string token)
        {
            var tokenRecord = await _unitOfWork.PasswordResetTokens
                .GetByTokenAndEmailAsync(token, email);

            return tokenRecord != null
                   && !tokenRecord.IsUsed
                   && tokenRecord.ExpiryTime > DateTime.Now;
        }

        public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var tokenRecord = await _unitOfWork.PasswordResetTokens
                .GetByTokenAndEmailAsync(token, email);

            if (tokenRecord == null || tokenRecord.IsUsed || tokenRecord.ExpiryTime < DateTime.Now)
                return false;

            var user = await _unitOfWork.Users.GetByEmailAsync(email);
            if (user == null) return false;

            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.IsFirstLogin = false;
            tokenRecord.IsUsed = true;

            await _unitOfWork.Users.Update(user);
            await _unitOfWork.PasswordResetTokens.Update(tokenRecord);

            return await _unitOfWork.SaveChangesAsync() > 0;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            if (user.IsFirstLogin)
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
                user.IsFirstLogin = false;
            }
            else
            {
                bool isCorrect;
                try
                {
                    isCorrect = BCrypt.Net.BCrypt.Verify(oldPassword, user.Password);
                }
                catch (BCrypt.Net.SaltParseException)
                { 
                    isCorrect = user.Password == oldPassword;
                }

                if (!isCorrect) return false;

                user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            }

            await _unitOfWork.Users.Update(user);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }
        private static string GenerateOtp()
        {
            return Random.Shared.Next(100000, 999999).ToString();
        }


        public async Task<bool> ResetPasswordAsync(int userId)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(userId);
            if (user == null) return false;

            user.Password = BCrypt.Net.BCrypt.HashPassword(DEFAULT_PASSWORD);
            user.IsFirstLogin = true;

            await _unitOfWork.Users.Update(user);
            return await _unitOfWork.SaveChangesAsync() > 0;
        }


        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return users.Select(MapToDto).ToList();
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            return user == null ? null : MapToDto(user);
        }

        public async Task Update(UserDto dto)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(dto.Id);
            if (user == null) return;

            user.Email = dto.Email;
            user.Role = dto.Role;
            user.IsActive = dto.IsActive;

            await _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            await _unitOfWork.Users.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<UserDto>> AdvancedSearchAsync(UserSearchDto dto)
        {
            var users = await _unitOfWork.Users.AdvancedSearchAsync(dto);
            return users.Select(MapToDto).ToList();
        }

        private static UserDto MapToDto(User u)
        {
            return new UserDto
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                IsFirstLogin = u.IsFirstLogin,
                CreatedAt = u.CreatedAt
            };
        }
    }
}
