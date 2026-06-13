using Application.DTOs;

namespace Application.Interfaces.IServices
{
    public interface IBannerService
    {
        Task<List<BannerDto>> GetActiveBannersAsync();
        Task<List<BannerDto>> GetAllAsync();
        Task<BannerDto?> GetByIdAsync(int id);
        Task CreateAsync(BannerDto dto);
        Task UpdateAsync(BannerDto dto);
        Task DeleteAsync(int id);
        Task ToggleStatusAsync(int id);
    }


}
