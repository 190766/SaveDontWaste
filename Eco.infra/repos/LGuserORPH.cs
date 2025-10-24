using ceo.infra.DB;
using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eco.infra.repos
{
    public class LGuserORPH : ILGUSERORPH
    {
        private readonly APPDB aPPDB;
        public LGuserORPH(APPDB aPPDB)
        {
            this.aPPDB = aPPDB;
        }

        public async Task<bool> RegisterAsecomercer(Userophanagehelper userophanagehelper, LGUSerORPh lGUSerORPh)
        {
            await aPPDB.Database.BeginTransactionAsync();
            return true;
          }

        public Task<bool> RegisterLGUUserAsync(object name, object email, object password, object phonenumber, object lGUName)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RegisterLGUUserAsync(string email)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RegisterLGUUserAsync(string? email, int phonenumber)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UnregisterAsecomercer(string email)
        {
            await aPPDB.Database.BeginTransactionAsync(); return true;
         }

        public async Task<bool> UnregisterAsecomercer(int phonenumber)
        {
            await aPPDB.Database.BeginTransactionAsync();
            return true;
         }

        public async Task<bool> UnregisterAsecomercer(Userophanagehelper userophanagehelper, LGUSerORPh lGUSerORPh)
        {
            await aPPDB.Database.BeginTransactionAsync();  
            return true;
         }
    }
}
