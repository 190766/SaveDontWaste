using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{
    public class LGUSerECO
    {
        public required string email { get; set; }
        public required string password { get; set; }
        public required int phone { get; set; }
        public required string imageurl { get; set; }
        public ICollection<Userecomercer> EcoMerceers { get; set; } = new List<Userecomercer>();
    }
}
