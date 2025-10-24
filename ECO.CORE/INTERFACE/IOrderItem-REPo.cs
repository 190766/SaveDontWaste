using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.INTERFACE
{
    public interface IOrderItem_REPo
	{
        Task<IEnumerable<Order>> GetAllOrderAsync();
        Task<Order> GetorderByIdAsync(int id);
        Task AddOrderAsync(Order order);
        Task UpdateOrder(Order order);
        //Task DeleteOrder(int id);
        //	Task DeleteOrderAsync( Order order);
        Task DeleteOrderAsync(string name, int id, Order order);
        Task findasync(int id);
        Task DeleteOrderAsync(int id);
        Task GetOrderItemsByOrderIdAsync(int orderId);
        Task<bool> AddOrderItemAsync(int orderId, int productId, int quantity, decimal price);
        Task DeleteOrderItemAsync(int orderItemId);
    }
}
