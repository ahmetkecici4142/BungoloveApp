using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Application.Repositories;
using Domain.Entities;
using Persistence.Contexts;

namespace Persistence.Repositories
{
    public class AppUserWriteRepository(BungoloveContext context) : WriteRepository<AppUser>(context), IAppUserWriteRepository
    {

    }
}