using ECOKHAERAPP.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.INTERFACE
{
    public interface ILGORPH
    {
        Task<bool> RegisterAsecomercer(ENTITY.Createuserorphanage createuserorphanage , LGUSerORPh lGUSerORPh);
        Task<bool> UnregisterAsecomercer(string email);
        Task<bool> UnregisterAsecomercer(int phonenumber);
        Task<bool> UnregisterAsecomercer(ENTITY.Createuserorphanage createuserorphanage, LGUSerORPh lGUSerORPh);
    }
}
