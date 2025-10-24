using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{
	public  class Category1
	{
		public int id {  get; set; }
		public string name { get; set; }
		= string.Empty;
		public string description { get; set; } = string.Empty;
		public ICollection<Product1>?products { get; set; }
	}
}
