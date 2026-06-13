using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class StaffSearchDto
    {
        public string? Keyword { get; set; }
        public bool? IsActive {  get; set; }
        public int? UserId { get; set; }
        public DateTime? JoinFrom { get; set; }
        public DateTime? JoinTo { get; set; }
    }
}
