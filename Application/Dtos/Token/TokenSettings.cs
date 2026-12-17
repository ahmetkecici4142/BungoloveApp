using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Dtos.Token
{
    public class TokenSettings
    {
        public string? Audience { get; set; }
        public string? Issuer { get; set; }
        public int AccessTokenExpiration { get; set; }
        public string? SecretKey { get; set; }
    }
}