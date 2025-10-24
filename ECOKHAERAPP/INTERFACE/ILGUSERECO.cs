using ECOKHAERAPP.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.INTERFACE
{
    public interface ILGUSERECO
    {
        Task<bool> RegisterLGUUser(ENTITY.LGUSerORPh lguuser , CreateAsecomercer createAsecomercer);
        Task<bool> UnregisterLGUUser(string email);
        Task<bool> UnregisterLGUUser(int phonenumber);
        Task<bool> UnregisterLGUUser(ENTITY.LGUSerORPh lguuser , CreateAsecomercer createAsecomercer);
        Task<bool> UnregisterLGUUser(ENTITY.LGUSerECO lguuser , CreateAsecomercer createAsecomercer);
    }
}
