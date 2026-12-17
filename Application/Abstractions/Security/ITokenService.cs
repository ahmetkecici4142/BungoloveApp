using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Dtos;
using Domain.Entities;

namespace Application.Abstractions.Security
{
    public interface ITokenService
    {
        AccessToken CreateAccessToken(int second, AppUser appUser);
        string CreateRefreshToken();
    }
}