
using AutoMapper;
using ECO.CORE.ENTITY;
using ECOKHAERAPP.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.Automapper
{
	public class AutoMapper   : Profile
	{
		public AutoMapper() 
		{
			CreateMap<Product1,Product>().ReverseMap();
			CreateMap<Createuserorphanage, Userophanagehelper>().ReverseMap();
		    CreateMap<CreateAsecomercer,Userecomercer>().ReverseMap();
			CreateMap<CreateCatgory, Category>().ReverseMap();
			CreateMap<Category, Category>().ReverseMap();
			CreateMap<Createuserorphanage, Userophanagehelper>().ReverseMap();
			CreateMap<CreateOrderDto, Order>().ReverseMap();
			CreateMap<Createproduct, Product>().ReverseMap();
			CreateMap<CreateCatgory,Category>().ReverseMap();
			CreateMap<Userophanagehelper, UserOrphaneger>().ReverseMap();
			CreateMap<Customer1, Customer>().ReverseMap();
			CreateMap<CreateCustomer, Customer>().ReverseMap();

			CreateMap<ECO.CORE.ENTITY.LGUSerORPh,Userophanagehelper>().ReverseMap();
			CreateMap<ECO.CORE.ENTITY.LGUSerECO,Userecomercer>().ReverseMap();
			CreateMap<ECO.CORE.ENTITY.LGUSerECO,UserOrphaneger>().ReverseMap();
			CreateMap<ECO.CORE.ENTITY.LGUSerORPh,Userecomercer>().ReverseMap();



            CreateMap<Order1,Order>().ReverseMap();
			

		}
	}
}
