using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Dtos;

namespace Application.Abstractions.Services
{
    public interface IAuthService
    {
        Task<AccessToken> LoginAsync();
    }
}