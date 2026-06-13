using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs
{
    public class UserSearchDto
    {
        public string? Keyword { get; set; }
        public string? UserName {  get; set; }
        public UserRole? Role { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
