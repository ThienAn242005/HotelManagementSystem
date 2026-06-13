using Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IServices;

public interface ISService
{
    Task<List<ServiceDto>> GetAllAsync();
    Task<ServiceDto?> GetByIdAsync(int id);
    Task AddAsync(ServiceDto dto);
    Task Update(ServiceDto dto);
    Task<List<ServiceDto>> AdvancedSearchAsync(ServiceSearchDto dto);
    Task SoftDeleteAsync(int id);
    Task HardDeleteAsync(int id);
}
