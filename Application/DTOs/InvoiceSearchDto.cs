using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class InvoiceSearchDto
    {
        public string? Keyword { get; set; }
        public bool? IsPaid { get; set; }
        public decimal? MinAmount { get; set; }
        public int BookingId { get; set; }
        public decimal? MaxAmount { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? StaffId { get; set; }
        public int? RoomId { get; set; }
    }
}
