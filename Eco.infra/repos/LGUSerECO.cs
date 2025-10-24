using ceo.infra.DB;
using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eco.infra.repos
{
    public class LGUSerECO : ILGUSERECO
    {
        private readonly APPDB _context;
        public LGUSerECO(APPDB context)
        {
            _context = context;
        }

        public async Task<bool> RegisterLGUUser(ECO.CORE.ENTITY.LGUSerECO lguuser, Userecomercer userecomercer)
        {
            await _context.Set<ECO.CORE.ENTITY.LGUSerECO>().AddAsync(lguuser);
            await _context.Userecomercers.AddAsync(userecomercer);
            await  _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnregisterLGUUser(string email)
        {
            var LO = await _context.Set<ECO.CORE.ENTITY.LGUSerECO>().FirstOrDefaultAsync(u => u.email == email);
            if (LO != null)
            {
                _context.Set<ECO.CORE.ENTITY.LGUSerECO>().Remove(LO);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;


        }

        public async Task<bool> UnregisterLGUUser(int phonenumber)
        {
            var LO = await _context.Set<ECO.CORE.ENTITY.LGUSerECO>().FirstOrDefaultAsync(u => u.phonenum == phonenumber);
            if (LO != null)
            {
                _context.Set<ECO.CORE.ENTITY.LGUSerECO>().Remove(LO);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> UnregisterLGUUser(ECO.CORE.ENTITY.LGUSerECO lguuser, Userecomercer userecomercer)
        {
            var LO = await _context.Set<ECO.CORE.ENTITY.LGUSerECO>().FirstOrDefaultAsync(u => u.email == lguuser.email && u.phonenum == lguuser.phonenum);
            if (LO != null)
            {
                _context.Set<ECO.CORE.ENTITY.LGUSerECO>().Remove(LO);
                var UO = await _context.Userecomercers.FirstOrDefaultAsync(u => u.email == userecomercer.email && u.numberphone == userecomercer.numberphone);
                if (UO != null)
                {
                    _context.Userecomercers.Remove(UO);
                }
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
