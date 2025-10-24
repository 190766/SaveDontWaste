using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.ENTITY
{
	public class Order
	{
 
        public int Id { get; set; }
		public DateTime OrderDate { get; set; }
		public decimal TotalAmount { get; set; }
		public string? ShippingAddress { get; set; }
		public string? Status { get; set; }
		public int CustomerId { get; set; }
		public Customer? Customer { get; set; }
		public ICollection<OrderItem>? OrderItems { get; set; }
		public int UserId { get; set; } = 0;
		public Userophanagehelper? User { get; set; }
		public string BillingAddress { get; set; } = string.Empty;
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public int TotalAmountamount { get; set; }
    }
}
