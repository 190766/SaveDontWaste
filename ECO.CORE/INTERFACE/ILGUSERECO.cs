using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECO.CORE.ENTITY;

namespace ECO.CORE.INTERFACE
{
    public interface ILGUSERECO
    {
        Task<bool> RegisterLGUUser(LGUSerECO lguuser, Userecomercer userecomercer);
        Task<bool> UnregisterLGUUser(string email);
        Task<bool> UnregisterLGUUser(int phonenumber);
        Task<bool> UnregisterLGUUser(LGUSerECO lguuser, Userecomercer userecomercer);
    }
}
