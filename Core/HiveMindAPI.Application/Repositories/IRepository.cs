using HiveMindAPI.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Application.Repositories
{
    public interface IRepository<T> where T : BaseEntity // Base Entity yaptık çünkü Base Entityden türemeyen bir sınıf içeri sızamasın. Zaten Base Entity bir üst sınıf olduğu için alt sınıflar kolayca girebilir.
    {
        DbSet<T> Table { get; } //Sadece erişim var, değiştirilemesin (set edilemesin). yoksa mimariyi bozar
    }
}
