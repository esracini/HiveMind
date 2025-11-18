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
    public class CountryReadRepository : ReadRepository<Country>, ICountryReadRepository
    {
        public CountryReadRepository(HiveMindAPIDbContext context) : base(context)
        {
        }
    }
}
