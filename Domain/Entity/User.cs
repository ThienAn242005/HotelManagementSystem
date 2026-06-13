using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public UserRole Role { get; set; }
        public string Email { get; set; }
        public string? Avatar { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsFirstLogin { get; set; } = true;
        public DateTime CreatedAt { get; set; }= DateTime.Now;
        public bool IsDeleted { get; set; } = false;
        public ICollection<ExternalLogin> ExternalLogins { get; set; }
        = new List<ExternalLogin>();


    }
}
