using AutoMapper;
using ECOKHAERAPP.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.SERVICE
{
  public class LGUSERECO : INTERFACE.ILGUSERECO
    {
        private readonly ECO.CORE.INTERFACE.ILGUSERECO _lGUSERECO;
        private readonly IMapper _mapper;
        public LGUSERECO(ECO.CORE.INTERFACE.ILGUSERECO lGUSERECO, IMapper mapper)
        {
            _lGUSERECO = lGUSERECO;
            _mapper = mapper;
        }

        public async Task<bool> RegisterLGUUser(LGUSerORPh lguuser, CreateAsecomercer createAsecomercer)
        {
            var lguusercore1 = _mapper.Map<ECO.CORE.ENTITY.LGUSerECO>(lguuser);
            var createAsecomercercore = _mapper.Map<ECO.CORE.ENTITY.Userecomercer>(createAsecomercer);
            return await _lGUSERECO.RegisterLGUUser(lguusercore1, createAsecomercercore);
        }

        public async Task<bool> UnregisterLGUUser(string email)
        {
            var Em = _mapper.Map<ECO.CORE.ENTITY.LGUSerECO>(email);
            return true;
         }

        public async Task<bool> UnregisterLGUUser(int phonenumber)
        {
            var lguUserCore = _mapper.Map<ECO.CORE.ENTITY.LGUSerECO>(phonenumber);
            // The mapping is synchronous, so remove 'await'
            // If you need to call an async method, do so here. For now, just return true as before.
            return true;
        }

        public async Task<bool> UnregisterLGUUser(LGUSerORPh lguuser, CreateAsecomercer createAsecomercer)
        {
            var lguusercore = _mapper.Map<ECO.CORE.ENTITY.LGUSerECO>(lguuser);  
            var createAsecomercercore = _mapper.Map<ECO.CORE.ENTITY.Userecomercer>(createAsecomercer);
            return await _lGUSERECO.UnregisterLGUUser(lguusercore, createAsecomercercore);

        }

        public async Task<bool> UnregisterLGUUser(LGUSerECO lguuser, CreateAsecomercer createAsecomercer)
        {
            var lguusercore = _mapper.Map<ECO.CORE.ENTITY.LGUSerECO>(lguuser);
            var createAsecomercercore = _mapper.Map<ECO.CORE.ENTITY.Userecomercer>(createAsecomercer);
            return await _lGUSERECO.UnregisterLGUUser(lguusercore, createAsecomercercore);
        }
    }
}
