using Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity
{
    public class Booking
    {
        public int Id { get; set; }
        [ForeignKey("CustomerId")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int RoomId {  get; set; }
        [ForeignKey("RoomId")]
        public Room? Room { get; set; }
        public DateTime CheckinDate { get; set; }
        public DateTime CheckoutDate { get; set; }
        public int NumberOfGuest { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }=false;
        public ICollection<BookingService> BookingServices { get; set; }=new List<BookingService>();
        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();


    }
}
