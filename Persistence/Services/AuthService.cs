using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Abstractions.Security;
using Application.Abstractions.Services;
using Application.Abstractions.Services.AppUser;
using Application.Dtos;
using Application.Dtos.Auth;
using Application.Repositories;
using Domain.Entities;

namespace Persistence.Services
{
    public class AuthService
    (IUserService userService, IRefreshTokenReadRepository refreshTokenReadRepository,
     IPasswordHasher passwordHasher, ITokenService tokenService)
    : IAuthService
    {
        public async Task<AuthResponse> RegisterAsync(RegisterRequest registerRequest)
        {
            var normalizedEmail = registerRequest.Email.Trim().ToLowerInvariant();
            if (await userService.EmailExistAsync(normalizedEmail))
            {
                return AuthResponse.Failure("This Email Exist");
            }
            var user = new AppUser
            {
                Email = normalizedEmail,
                EmailConfirmed = true,
                IsActive = true,
                FirstName = registerRequest.FirstName,
                LastName = registerRequest.LastName,
                LastLoginAt = DateTime.Now,
                PasswordHash = passwordHasher.Hash(registerRequest.Password)
            };

            return new AuthResponse { };
        }
        public Task<AccessToken> LoginAsync()
        {
            return null;
        }
    }
}