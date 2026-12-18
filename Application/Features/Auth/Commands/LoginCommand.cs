using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;

namespace Application.Features.Auth.Commands
{
    public class LoginCommand : IRequest
    {
        public int Email { get; set; }
    }
}