using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Abstractions.Security;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController(ITokenService tokenService) : ControllerBase
    {
        [HttpGet]
        public IActionResult Login()
        {
            var appUser = new AppUser
            {
                Id = Guid.NewGuid(),
                Email = "keciciahmet41@gmail.com",
                FirstName = "Ahmet",
                LastName = "Keçici"
            };

            var token = tokenService.CreateAccessToken(50, appUser);

            return Ok(token);

        }
    }
}