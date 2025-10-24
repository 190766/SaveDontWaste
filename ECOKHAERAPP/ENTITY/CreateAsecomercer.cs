using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{ 

    public class CreateAsecomercer
	{
		public required string email {  get; set; }
		public required string password { get; set; }
		public required int phonenumber { get; set; }
		public required string imageurl {  get; set; }
	}
}
