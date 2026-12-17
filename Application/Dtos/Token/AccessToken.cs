using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class AccessToken
    {
        public string? Token { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}