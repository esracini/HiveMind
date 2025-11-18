using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HiveMindAPI.Domain.Entities.Enums
{
    public enum ReadingStatus
    {
        None = 0,
        WantToRead = 1,     // okuyacak
        Reading = 2,        // okuyorum
        Read = 3,           // okudum
        Abandoned = 4       // yarım bıraktım
    }
}
