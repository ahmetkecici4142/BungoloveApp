using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Common;

namespace Domain.Entities
{
    public class AppUser : BaseEntity
    {
        public string? Email { get; set; }

        public string? PasswordHash { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool? EmailConfirmed { get; set; }
        public bool? IsActive { get; set; } = true;
        public DateTime? LastLoginAt { get; set; }

        public ICollection<RefreshToken>? RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}