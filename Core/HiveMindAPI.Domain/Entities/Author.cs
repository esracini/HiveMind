using HiveMindAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Domain.Entities
{
    public class Author:BaseEntity
    {
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public DateTime? DeathDate { get; set; }

        public int CountryId { get; set; }
        public Country Country { get; set; }

        public ICollection<Book> Books { get; set; }
    }
}
