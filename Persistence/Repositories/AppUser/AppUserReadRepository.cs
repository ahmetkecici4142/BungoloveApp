using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Repositories;
using Domain.Entities;
using Persistence.Contexts;

namespace Persistence.Repositories
{
    public class AppUserReadRepository(BungoloveContext context) : ReadRepository<AppUser>(context), IAppUserReadRepository
    {

    }
}