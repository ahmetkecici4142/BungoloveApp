using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Application.Abstractions.Security;
using Application.Dtos;
using Application.Dtos.Token;
using Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Services.Token
{
    public class TokenService(IOptions<TokenSettings> tokenSettingsOption) : ITokenService
    {
        private readonly TokenSettings tokenSettings = tokenSettingsOption.Value;

        public AccessToken CreateAccessToken(int second, AppUser appUser)
        {

            var claims = new Claim[]
            {
new Claim(JwtRegisteredClaimNames.Sub,appUser.Id.ToString()),
new Claim(JwtRegisteredClaimNames.Email,appUser.Email)
            };
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(tokenSettings.SecretKey));
            var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512);
            var token = new JwtSecurityToken(
                issuer: tokenSettings.Issuer,
                audience: tokenSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                notBefore: DateTime.UtcNow,
                signingCredentials: signingCredentials
            );
            string tokenValue = new JwtSecurityTokenHandler().WriteToken(token);
            return new AccessToken
            {
                Token = tokenValue,
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };
        }

        public string CreateRefreshToken()
        {
            throw new NotImplementedException();
        }
    }
}