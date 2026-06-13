using System.Text.Json.Serialization;

namespace Domain.Entity
{
    public class Staff
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public string StaffCode { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
        public string? Email { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public bool IsDeleted { get; set; } = false;
    }
}
