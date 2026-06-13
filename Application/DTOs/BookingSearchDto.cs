using Domain.Enums;

namespace Application.DTOs
{
    public class BookingSearchDto
    {
        public string? Keyword { get; set; } 
        public BookingStatus? Status { get; set; } 
        public DateTime? FromDate { get; set; } 
        public DateTime? ToDate { get; set; } 
        public int? RoomId { get; set; }  
    }
}
