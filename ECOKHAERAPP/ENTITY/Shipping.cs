using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{
	public class Shipping
	{
		public int ID { get; set; }
		public string? Name { get; set; }
		public string? Description { get; set; }
		public string? zipcode { get; set; }
         public string? address { get; set; }
		public int numberphone { get; set; }
		public UserOrphaneger? Userorphanager { get; set; }
		public decimal shippingcost { get; set; }
    }
}
