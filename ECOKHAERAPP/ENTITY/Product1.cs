using ECO.CORE.ENTITY;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{
	public class Product1
	{
 		public string name { get; set; } = string.Empty;
		public string description { get; set; } = string.Empty;
		public string? category { get; set; }
		public string categoryId { get; set; } = string.Empty;
		 
		public IFormFile? imageData { get; set; }
        public ICollection<Category>? categories { get; set; }
	
	}
}
