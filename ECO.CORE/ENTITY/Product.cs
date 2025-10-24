
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http; // Required for IFormFile
using System.ComponentModel.DataAnnotations.Schema; // Required for [NotMapped]
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 

namespace ECO.CORE.ENTITY
{
	public class Product
	{
		public int Id { get; set; }
		public string? Name { get; set; } 
		public string? Description { get; set; }
		public string? Category { get; set; }
         public string? Stock { get; set; }

		[NotMapped]
		public IFormFile? ImageData { get; set; }
        public string? ImagePath { get; set; }
    }
}
