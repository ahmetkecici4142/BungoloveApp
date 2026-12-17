using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Dtos
{
    public class AuthResponse
    {
        public bool Succeeded { get; set; }
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? AccessTokenExpiresAt { get; set; }
        public Guid? UserId { get; set; }
        public IEnumerable<string> Errors { get; set; } = Array.Empty<string>();

        public static AuthResponse Success(
            string accessToken,
            string refreshToken,
            DateTime expiresAt,
            Guid userId) => new()
            {
                Succeeded = true,
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                AccessTokenExpiresAt = expiresAt,
                UserId = userId
            };

        public static AuthResponse Failure(params string[] errors) => new()
        {
            Succeeded = false,
            Errors = errors
        };
    }
}