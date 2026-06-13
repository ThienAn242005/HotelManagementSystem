using Domain.Enums;

namespace Application.DTOs
{
    public class InvoiceDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public DateTime CheckInDate { get; set; } 
        public DateTime CheckOutDate { get; set; }
        public string CustomerName { get; set; } = null!;
        public string RoomNumber { get; set; } = null!;
        public int? StaffId { get; set; }
        public string StaffName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public string? Note {  get; set; } 
        public Decimal TotalAmount { get; set; }
        public decimal AmountToPay { get; set; } 
        public InvoiceType Type { get; set; } 
        public PaymentStatus Status { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}
