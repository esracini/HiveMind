using HiveMindAPI.Domain.Entities.Common;
using HiveMindAPI.Domain.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Domain.Entities
{
    public class UserBook:BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public ReadingStatus Status { get; set; } = ReadingStatus.None;
        public DateTime? StartedOn { get; set; }
        public DateTime? FinishedOn { get; set; }
        public byte? Rating { get; set; }  
        public bool Liked { get; set; }
    }
}
