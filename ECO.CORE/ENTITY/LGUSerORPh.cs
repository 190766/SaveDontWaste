using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.ENTITY
{
    public class LGUSerORPh
    {
        public required string email { get; set; }  
        public required string password { get; set; }
        public required int phone { get; set; }
        public required string imageurl { get; set; }
        public ICollection<Userophanagehelper> UserOrphangeers { get; set; } = new List<Userophanagehelper>();
    }
}
