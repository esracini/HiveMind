using HiveMindAPI.Application.Repositories;
using HiveMindAPI.Domain.Entities.Common;
using HiveMindAPI.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Persistence.Repositories
{
    public class ReadRepository<T> : IReadRepository<T> where T : BaseEntity
    {
        private readonly HiveMindAPIDbContext _context;
        public ReadRepository(HiveMindAPIDbContext context)
        {
            _context = context;  //Dependency injection
        }

        public DbSet<T> Table => _context.Set<T>();

        public IQueryable<T> GetAll() => Table;

        public IQueryable<T> GetWhere(Expression<Func<T, bool>> method)
            =>Table.Where(method);
        public async Task<T> GetByIdAsync(int id)
            =>await Table.FirstOrDefaultAsync(p => p.Id == id);


        public async Task<T> GetSingleAsync(Expression<Func<T, bool>> method)
            => await Table.FirstOrDefaultAsync(method);

    }
}
