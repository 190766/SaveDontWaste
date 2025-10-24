using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.ENTITY
{
    public class LGUSerECO
    {
        public int Id { get; set; }
        public required string name { get; set; }
        public required string email { get; set; }
        public required string password { get; set; }
        public required int phonenum { get; set; }
        public required string imageurl { get; set; }
        public ICollection<Userecomercer> EcoMerceers { get; set; } = new List<Userecomercer>();
    }
}
