using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class BookingServiceDto
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int ServiceId { get; set; }
        public int Quantity { get; set; }
        public string? ServiceName { get; set; } 
        public decimal Price { get; set; }     
        public decimal Total => Price * Quantity;

    }
}
