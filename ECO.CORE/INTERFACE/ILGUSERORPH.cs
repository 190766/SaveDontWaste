using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.INTERFACE
{
    public interface ILGUSERORPH
    {
        Task<bool> RegisterAsecomercer(ENTITY.Userophanagehelper userophanagehelper , ENTITY.LGUSerORPh lGUSerORPh);
        Task<bool> RegisterLGUUserAsync(object name, object email, object password, object phonenumber, object lGUName);
        Task<bool> RegisterLGUUserAsync(string email);
        Task<bool> RegisterLGUUserAsync(string? email, int phonenumber);
        Task<bool> UnregisterAsecomercer(string email);
        Task<bool> UnregisterAsecomercer(int phonenumber);
        Task<bool> UnregisterAsecomercer(ENTITY.Userophanagehelper userophanagehelper, ENTITY.LGUSerORPh lGUSerORPh);

    }
}
