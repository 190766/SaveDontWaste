using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.ENTITY
{
	public class Customer
	{
		public DateTime CreatedAt;
		public string? PhoneNumber;
		public DateTime UpdatedAt;
		public string? Phone;

		public int Id { get; set; }
		public string? Name { get; set; }
		public string? Email { get; set; }
		public string? Address { get; set; }
		public ICollection<Order>? Orders { get; set; }
		public ICollection<Userophanagehelper>? userophanagehelpers { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}
