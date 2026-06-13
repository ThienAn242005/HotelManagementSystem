using Domain.Enums;

namespace Application.DTOs
{
    public class CustomerDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string IdentityNumber { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Nationality { get; set; } = null!;
        public DateTime? DateOfBirth { get; set; }
        public string Email { get; set; } = null!;
        public int UserId { get; set; }
        public CustomerTier Tier { get; set; } = 0;
        public decimal TotalSpent { get; set; } = 0;
        public string? NextTierRequirement { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsFirstLogin { get; set; }
    }
}