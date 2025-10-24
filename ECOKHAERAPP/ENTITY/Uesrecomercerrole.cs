using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{
    public class Uesrecomercerrole
    {
        public int Id { get; set; }
        public int? userecomercerId { get; set; } = null;
        public Userecomercer? userecomercer { get; set; }
    }
}
