using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECOKHAERAPP.INTERFACE
{
	public interface IOrderService
	{
		Task<bool> PlaceOrderAsync(int userId, int productId, int quantity);
		Task<bool> CancelOrderAsync(int orderId);
		Task<bool> UpdateOrderStatusAsync(int orderId, string status);
		Task<string?> GetOrderStatusAsync(int orderId);
		Task<List<string>?> GetAllOrdersAsync(int userId);
		Task<List<string>?> GetAllOrdersAsync();
		Task<bool> isrealorderAsync(int orderId, int userId);
        Task GetOrderDetailsAsync(int orderId);
        Task<bool> PlaceOrderAsync(int customerId, int productId, object totalAmountamount);
    }
}
