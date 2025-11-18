using HiveMindAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Domain.Entities
{
    public class Quoite:BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } 
        public int BookId { get; set; }
        public Book Book { get; set; } 
    }
}
