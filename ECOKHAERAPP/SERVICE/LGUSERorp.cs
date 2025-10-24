using AutoMapper;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.ENTITY;
using ECOKHAERAPP.INTERFACE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.SERVICE
{
    public class LGUSERorp : ILGORPH
    {
        private readonly ECO.CORE.INTERFACE.ILGUSERORPH _lGUSERORPH;
        private readonly IMapper mapper;
         public LGUSERorp( ILGUSERORPH lGUSERORPH,IMapper mapper) {
            _lGUSERORPH = lGUSERORPH;
            this.mapper = mapper;
        }

        public async Task<bool> RegisterAsecomercer(Createuserorphanage createuserorphanage, LGUSerORPh lGUSerORPh)
        {
            var createuserorphanagecore = mapper.Map<ECO.CORE.ENTITY.Userophanagehelper>(createuserorphanage);
            var lGUSerORPhcore = mapper.Map<ECO.CORE.ENTITY.LGUSerORPh>(lGUSerORPh);
            return await _lGUSERORPH.RegisterAsecomercer( createuserorphanagecore, lGUSerORPhcore);
        }

        public async Task<bool> UnregisterAsecomercer(string email)
        {
            var emailcore = mapper.Map<string>(email);
            return await _lGUSERORPH.UnregisterAsecomercer(emailcore);
        }

        public async Task<bool> UnregisterAsecomercer(int phonenumber)
        {
            var phonenumbercore = mapper.Map<int>(phonenumber);
            return await _lGUSERORPH.UnregisterAsecomercer(phonenumbercore);
        }

        public async Task<bool> UnregisterAsecomercer(Createuserorphanage createuserorphanage, LGUSerORPh lGUSerORPh)
        {
            var createuserorphanagecore = mapper.Map<ECO.CORE.ENTITY.Userophanagehelper>(createuserorphanage);
            var lGUSerORPhcore = mapper.Map<ECO.CORE.ENTITY.LGUSerORPh>(lGUSerORPh);
            return await _lGUSERORPH.UnregisterAsecomercer(createuserorphanagecore, lGUSerORPhcore);
        }
    }
}
