using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.ENTITY
{
	public class Login
	{
		public required int numberphone {  get; set; }
		public required string password { get; set; }
		public required string email { get; set; }
	}
}
