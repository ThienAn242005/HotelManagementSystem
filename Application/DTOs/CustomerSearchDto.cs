using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class CustomerSearchDto
    {
        public string? Keyword { get; set; }
        public string? Nationality { get; set; }
        public DateTime? JoinedFrom { get; set; }
        public DateTime? JoinedTo { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
