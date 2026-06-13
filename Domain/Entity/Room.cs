using Domain.Enums;

namespace Domain.Entity
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = null!;
        public RoomStatus Status { get; set; }
        public RoomType RoomType { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public string? RoomImage { get; set; }
        public string? Description { get; set; }
        public int Floor { get; set; }
        public bool IsVipOnly { get; set; }

        public bool IsDeleted { get; set; } = false;
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}