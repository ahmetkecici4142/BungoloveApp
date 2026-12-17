using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Abstractions.Services.AppUser
{
    public interface IUserService
    {
        Task<bool> EmailExistAsync(string mail);

    }
}