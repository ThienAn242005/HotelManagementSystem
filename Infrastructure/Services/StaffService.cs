using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entity;
using Domain.Enums;

namespace Infrastructure.Services
{
    public class StaffService : IStaffService
    {
        private readonly IUnitOfWork _unitOfWork;

        public StaffService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<StaffDto>> GetAllAsync()
        {
            var staffList = await _unitOfWork.Staffs.GetAllAsync();
            return staffList.Select(MapToDto).ToList();
        }

        public async Task<StaffDto?> GetByIdAsync(int id)
        {
            var staff = await _unitOfWork.Staffs.GetByIdAsync(id);
            return staff != null ? MapToDto(staff) : null;
        }

        public async Task AddAsync(StaffDto dto)
        {
            try {
                string defaultHashedPassword = BCrypt.Net.BCrypt.HashPassword("123456");

                var allStaff = await _unitOfWork.Staffs.GetAllAsync();
                string newCode = $"STF{(allStaff.Count + 1):D3}";

                var newUser = new User
                {
                    Username = dto.Email ?? newCode,
                    Password = defaultHashedPassword,
                    Email = dto.Email,
                    Role = UserRole.Staff,
                    IsActive = true,
                    IsFirstLogin = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now
                };
                var staff = new Staff
                {
                    StaffCode = newCode,
                    FullName = dto.FullName,
                    PhoneNumber = dto.PhoneNumber,
                    Email = dto.Email,
                    IsActive = true,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    User = newUser
                };
                await _unitOfWork.Users.AddAsync(newUser);
                await _unitOfWork.Staffs.AddAsync(staff);
                await _unitOfWork.SaveChangesAsync();
            }catch(Exception ex)
            {
          var errorMessage = ex.InnerException?.Message ?? ex.Message;
        throw new Exception($"Lỗi khi thêm nhân viên: {errorMessage}");
    }
}

        public async Task Update(StaffDto dto)
        {
            var existingStaff = await _unitOfWork.Staffs.GetByIdAsync(dto.Id);
            if (existingStaff != null)
            {
                existingStaff.FullName = dto.FullName;
                existingStaff.PhoneNumber = dto.PhoneNumber;
                existingStaff.Email = dto.Email;
                existingStaff.IsActive = dto.IsActive;

                await _unitOfWork.Staffs.Update(existingStaff);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<List<StaffDto>> AdvancedSearchAsync(StaffSearchDto dto)
        {
            var staffList = await _unitOfWork.Staffs.AdvancedSearchAsync(dto);
            return staffList.Select(MapToDto).ToList();
        }

        public async Task SoftDeleteAsync(int id)
        {
            await _unitOfWork.Staffs.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(int id)
        {
            await _unitOfWork.Staffs.HardDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        private static StaffDto MapToDto(Staff s)
        {
            return new StaffDto
            {
                Id = s.Id,
                StaffCode = s.StaffCode,
                FullName = s.FullName,
                PhoneNumber = s.PhoneNumber,
                Email = s.Email,
                IsActive = s.IsActive
            };
        }
    }
}