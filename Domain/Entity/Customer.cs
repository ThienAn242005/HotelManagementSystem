using Domain.Enums;

namespace Domain.Entity
{
    public class Customer
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public  User User { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string IdentityNumber { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string? Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Nationality { get; set; }
        public string? Address { get; set; }
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public CustomerTier Tier { get; set; } = CustomerTier.Regular; 
        public decimal TotalSpent { get; set; } = 0; 
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
