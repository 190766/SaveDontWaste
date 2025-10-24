using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{
	public class Customer1
	{
		public int ID { get; set; }
		public string? Name { get; set; } 
		public string? Email { get; set; } 
		public string? PhoneNumber { get; set; }  
		public string? Address { get; set; }  
 	 
		public int zipcode { get; set; } = 0;
	}
}
