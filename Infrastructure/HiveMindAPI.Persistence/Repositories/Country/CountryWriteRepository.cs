using HiveMindAPI.Application.Repositories;
using HiveMindAPI.Domain.Entities;
using HiveMindAPI.Persistence.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Persistence.Repositories
{
    public class CountryWriteRepository : WriteRepository<Country>, ICountryWriteRepository
    {
        public CountryWriteRepository(HiveMindAPIDbContext context) : base(context)
        {
        }
    }
}
