using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{
	public class Createproduct
	{
		public int ID { get; set; }
		public required string Name { get; set; }
		public required string Description { get; set; }
		public int ProductID { get; set; }

		= 0;
		public required IFormFile ImageData { get; set; }
        public string ProductName { get; set; }
		= string.Empty;
		public string ProductDescription { get; set; } = string.Empty;

	
	}
}
