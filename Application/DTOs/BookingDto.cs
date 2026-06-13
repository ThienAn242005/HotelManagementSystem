using Domain.Enums;

namespace Application.DTOs
{
    public class BookingDto
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public CustomerTier? CustomerTier { get; set; }
        public string? CustomerFullName { get; set; }
        public string? CustomerPhone { get; set; }
        public string? CustomerEmail { get; set; }
        public int RoomId { get; set; }
        public string? RoomNumber { get; set; }
        public RoomType RoomType { get; set; }

        public DateTime CheckinDate { get; set; }
        public DateTime CheckoutDate { get; set; }
        public int DaysStay => (CheckoutDate.Date - CheckinDate.Date).Days <= 0 ? 1 : (CheckoutDate.Date - CheckinDate.Date).Days;
        public string? ServiceName { get; set; }

        public int NumberOfGuest { get; set; }
        public BookingStatus Status { get; set; }

        public int InvoiceId { get; set; }
        public decimal TotalAmount { get; set; } 
        public decimal AmountToPayNow { get; set; } 

        public bool IsPaid { get; set; } 
        public bool HasUnpaidInvoice { get; set; }
        public int? UnpaidInvoiceId { get; set; }

        public InvoiceDto? Invoice { get; set; }
        public List<BookingServiceDto> BookingServices { get; set; } = new();

        public DateTime CreatedAt { get; set; }

    }
}
