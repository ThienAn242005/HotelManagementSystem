using Application.DTOs;
using Application.Helpers;
using Application.Interfaces.IServices;
using Domain.Entity;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CustomerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<CustomerDto>> GetAllAsync()
        {
            var customers = await _unitOfWork.Customers.GetAllAsync();
            return customers.Select(MapToDto).ToList();
        }

        public async Task<CustomerDto?> GetByIdAsync(int id)
        {
            var customer = await _unitOfWork.Customers.GetByIdAsync(id);
            if (customer == null) return null;

            var dto = MapToDto(customer);

            dto.NextTierRequirement = GetNextTierInfo(customer.TotalSpent, customer.Tier);

            return dto;
        }
        public async Task<CustomerDto?> GetByUserIdAsync(int userId)
        {
            var customer = await _unitOfWork.Customers.GetByUserIdAsync(userId);

            if (customer == null) return null;

            var dto = MapToDto(customer);
            dto.NextTierRequirement = GetNextTierInfo(customer.TotalSpent, customer.Tier);

            return dto;
        }

        public async Task<CustomerDto?> GetByEmailAsync(string email)
        {
            var customer = await _unitOfWork.Customers.GetByEmailAsync(email);
            return customer != null ? MapToDto(customer) : null;
        }

        public async Task<CustomerDto> AddAsync(CustomerDto dto)
        {
            var newCustomer = new Customer
            {
                UserId = dto.UserId,
                FullName = dto.FullName,
                PhoneNumber = PhoneHelper.NormalizeVNPhone(dto.PhoneNumber),
                IdentityNumber = dto.IdentityNumber,
                Email = dto.Email,
                Nationality = dto.Nationality,
                DateOfBirth = dto.DateOfBirth,
                Tier = CustomerTier.Regular,
                TotalSpent = 0,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            };
            await _unitOfWork.Customers.AddAsync(newCustomer);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(newCustomer);
        }


        public async Task Update(CustomerDto dto)
        {
            var existingCustomer = await _unitOfWork.Customers.GetByIdAsync(dto.Id);
            if (existingCustomer != null)
            {
                existingCustomer.FullName = dto.FullName;
				existingCustomer.PhoneNumber = PhoneHelper.NormalizeVNPhone(dto.PhoneNumber);
				existingCustomer.IdentityNumber = dto.IdentityNumber;
                existingCustomer.Email = dto.Email;
                existingCustomer.Nationality = dto.Nationality;
                existingCustomer.DateOfBirth = dto.DateOfBirth;
                existingCustomer.UserId = dto.UserId;

                await _unitOfWork.Customers.Update(existingCustomer);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<List<CustomerDto>> AdvancedSearchAsync(CustomerSearchDto dto)
        {
            var customers = await _unitOfWork.Customers.AdvancedSearchAsync(dto);
            return customers.Select(MapToDto).ToList();
        }

        public async Task SoftDeleteAsync(int id)
        {
            await _unitOfWork.Customers.SoftDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task HardDeleteAsync(int id)
        {
            await _unitOfWork.Customers.HardDeleteAsync(id);
            await _unitOfWork.SaveChangesAsync();
        }

        private string GetNextTierInfo(decimal totalSpent, CustomerTier currentTier)
        {
            return currentTier switch
            {
                CustomerTier.Regular => $"Cần thêm {(5000000 - totalSpent):N0} VNĐ để lên Silver",
                CustomerTier.Silver => $"Cần thêm {(10000000 - totalSpent):N0} VNĐ để lên Gold",
                CustomerTier.Gold => $"Cần thêm {(20000000 - totalSpent):N0} VNĐ để lên VIP",
                CustomerTier.VIP => $"Cần thêm {(50000000 - totalSpent):N0} VNĐ để lên Diamond",
                CustomerTier.Diamond => "Bạn đã đạt cấp độ cao nhất!",
                _ => string.Empty
            };
        }

        private static CustomerDto MapToDto(Domain.Entity.Customer c)
        {
            return new CustomerDto
            {
                Id = c.Id,
                UserId = c.UserId,
                FullName = c.FullName,
                PhoneNumber = c.PhoneNumber,
                IdentityNumber = c.IdentityNumber,
                Email = c.Email,
                Nationality = c.Nationality,
                DateOfBirth = c.DateOfBirth,
                Tier = c.Tier,
                TotalSpent = c.TotalSpent,
                CreatedAt = c.CreatedAt,
                IsFirstLogin = c.User != null ? c.User.IsFirstLogin : false
            };
        }
    }
}