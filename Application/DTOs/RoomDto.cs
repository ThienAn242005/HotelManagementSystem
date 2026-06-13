using Domain.Enums;

namespace Application.DTOs
{
    public class RoomDto
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = null!;
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public RoomStatus Status { get; set; }
        public RoomType RoomType { get; set; }
        public string? RoomImage { get; set; }

        public string? LastCustomerName { get; set; }
        public DateTime? LastCheckoutDate { get; set; }
        public int? LastBookingId { get; set; }
        public int? LastInvoiceId { get; set; }
        public int? CurrentBookingId { get; set; }
        public BookingStatus? CurrentBookingStatus { get; set; }


    }
}