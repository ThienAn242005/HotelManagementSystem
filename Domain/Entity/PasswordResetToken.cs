using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
        public class PasswordResetToken
        {
            public int Id { get; set; }
            public string Email { get; set; }
            public string Token { get; set; }
            public DateTime ExpiryTime { get; set; }
            public DateTime CreatedAt { get; set; }
            public bool IsUsed { get; set; }
        }
    }
