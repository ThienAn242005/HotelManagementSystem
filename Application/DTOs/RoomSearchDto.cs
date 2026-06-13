using Domain.Enums;

namespace Application.DTOs
{
    public class RoomSearchDto
    {
        public string? Keyword { get; set; }
        public string? RoomNumber {  get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? Capacity { get; set; }
        public RoomType? RoomType { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    
    }
}
