using Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class Invoice
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        [ForeignKey("BookingId")]
        public Booking Booking { get; set; } = null!;

        public int? StaffId { get; set; }
        public Staff? Staff { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AmountToPay { get; set; }
        public InvoiceType Type { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Unpaid;

        public bool IsPaid { get; set; }
        public string? Note { get; set; }
        public DateTime? PaidDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public virtual ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
    }
}