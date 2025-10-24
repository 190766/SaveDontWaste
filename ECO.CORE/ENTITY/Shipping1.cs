using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.ENTITY
{
	public class Shipping1
	{
		public int ID { get; set; }
		public string? Name { get; set; }
		public string? Description { get; set; }
		public string? zipcode { get; set; }

		public string? address { get; set; }
		public int numberphone {  get; set; }
        public string? CreatedBy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int OrderId { get; set; }
        public DateTime PickupDate { get; set; }
        public string? Status { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime UpdatedAt { get; set; }
        public decimal shippingcost { get; set; }
    }
}
