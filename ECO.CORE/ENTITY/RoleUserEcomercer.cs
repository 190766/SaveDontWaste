using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.ENTITY
{
    public class RoleUserEcomercer
    {
        public int Id { get; set; }
        public int? EcomercerId { get; set; }
        public Userecomercer? Ecomercer { get; set; }
    }
}
