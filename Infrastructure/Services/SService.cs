using Application.DTOs;
using Application.Interfaces.IServices;
using Domain.Entity;

namespace Infrastructure.Services
{
    public class SService : ISService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ServiceDto>> GetAllAsync()
        {
            var services = await _unitOfWork.Services.GetAllAsync();
            return services.Select(MapToDto).ToList();
        }

        public async Task<ServiceDto?> GetByIdAsync(int id)
        {
            var service = await _unitOfWork.Services.GetByIdAsync(id);
            return service != null ? MapToDto(service) : null;
        }

        public async Task AddAsync(ServiceDto dto)
        {
            var newService = MapToEntity(dto);
            await _unitOfWork.Services.AddAsync(newService);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(ServiceDto dto)
        {
            var existingService = await _unitOfWork.Services.GetByIdAsync(dto.Id);
            if (existingService != null)
            {
                existingService.ServiceName = dto.ServiceName;
                existingService.Price = dto.Price;
                existingService.IsActive = dto.IsActive;

                await _unitOfWork.Services.Update(existingService);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task SoftDeleteAsync(int id)
        {
            await _unitOfWork.Services.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(int id)
        {
            await _unitOfWork.Services.HardDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<ServiceDto>> AdvancedSearchAsync(ServiceSearchDto dto)
        {
            var services = await _unitOfWork.Services.AdvancedSearchAsync(dto);
            return services.Select(MapToDto).ToList();
        }

        private static ServiceDto MapToDto(HService s)
        {
            return new ServiceDto
            {
                Id = s.Id,
                ServiceName = s.ServiceName,
                Price = s.Price,
                IsActive = s.IsActive
            };
        }

        private static HService MapToEntity(ServiceDto dto)
        {
            return new HService
            {
                ServiceName = dto.ServiceName,
                Price = dto.Price,
                IsActive = true,
                IsDeleted = false
            };
        }
    }
}