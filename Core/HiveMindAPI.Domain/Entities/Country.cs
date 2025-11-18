using HiveMindAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Domain.Entities
{
    public class Country:BaseEntity
    {
        public string Name { get; set; }

        public ICollection<Author> Authors { get; set; } = new List<Author>();
    }
}
