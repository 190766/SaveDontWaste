using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.ENTITY
{
    public class RoleOrphanageHelper
    {
        public int Id { get; set; }
        public int? OrphanagehelperId { get; set; }
        public Userophanagehelper? Orphanagehelper { get; set; }

    }
}
