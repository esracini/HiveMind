using HiveMindAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Domain.Entities
{
    public class User:BaseEntity
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? DisplayName { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<Quoite> Quoites { get; set; }
        public ICollection<UserBook> UserBooks { get; set; }

    }
}
