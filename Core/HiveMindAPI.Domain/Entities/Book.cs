using HiveMindAPI.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Domain.Entities
{
    public class Book:BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Language { get; set; }
        public int PageCount { get; set; }
        public int PublishedYear { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<Quoite> Quoites { get; set; }
        public ICollection<UserBook> UserBooks { get; set; }

    }
}
