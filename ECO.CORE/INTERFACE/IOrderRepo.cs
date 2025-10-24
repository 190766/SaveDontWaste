using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.INTERFACE
{
    public interface IOrderRepo
	{
		Task<IEnumerable<Order>> GetAllOrdersAsync(int userId);
		Task<Order?> GetOrderByIdAsync(int id);
		Task AddOrderByAsync(Order order);
		Task UpdateOrderByAsync(Order order);
		Task DeleteOrderByAsync(int id);
        Task<bool> CancelOrderAsync(int orderId);
        Task<IEnumerable<object>> GetAllOrdersAsync();
        Task<bool> isrealorderAsync(int orderId, int userId);
        Task<bool> PlaceOrderAsync(int userId, int productId, int quantity);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
    }
}
