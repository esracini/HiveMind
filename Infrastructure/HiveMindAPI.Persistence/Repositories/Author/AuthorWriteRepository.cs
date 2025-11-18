using HiveMindAPI.Application.Repositories;
using HiveMindAPI.Domain.Entities;
using HiveMindAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Persistence.Repositories
{
    public class AuthorWriteRepository : WriteRepository<Author>, IAuthorWriteRepository
    {
        public AuthorWriteRepository(HiveMindAPIDbContext context) : base(context)
        {
        }
    }
}
