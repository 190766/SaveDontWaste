using ceo.infra.DB;
 using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ceo.infra.repos
{
    public class OrderITemREPO : IOrderItem_REPo
    {
        private readonly APPDB aPPDB;
        public OrderITemREPO(APPDB aPPDB)
        {
            this.aPPDB = aPPDB;
        }

        public async Task AddOrderAsync(Order order)
        {
            await aPPDB.Orders.AddAsync(order);
            await aPPDB.SaveChangesAsync();
        }

        public Task<bool> AddOrderItemAsync(int orderId, int productId, int quantity, decimal price)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteOrderAsync(string name, int id, Order order)
        {
            var existingOrder = await aPPDB.Orders.FindAsync(id);
            if (existingOrder != null)
            {
                aPPDB.Orders.Remove(existingOrder);
                await aPPDB.SaveChangesAsync();
            }
        }

        public async Task DeleteOrderAsync(int id)
        {
            var existingOrder = await aPPDB.Orders.FindAsync(id);
            if (existingOrder != null)
            {
                aPPDB.Orders.Remove(existingOrder);
                await aPPDB.SaveChangesAsync();
            }
        }

        public Task DeleteOrderItemAsync(int orderItemId)
        {
            throw new NotImplementedException();
        }

        public async Task findasync(int id)
        {
            var order = await aPPDB.Orders.FindAsync(id);
            if (order != null)
            {
                aPPDB.Orders.Remove(order);
                await aPPDB.SaveChangesAsync();
            }

        }

        public async Task<IEnumerable<Order>> GetAllOrderAsync()
        {
            return await Task.FromResult(aPPDB.Orders.ToList());

        }

        public async Task<Order> GetorderByIdAsync(int id)
        {
            var order = await aPPDB.Orders.FindAsync(id);
            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {id} not found.");
            }
            return order;
        }

        public Task GetOrderItemsByOrderIdAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateOrder(Order order)
        {
            var existingOrder = await aPPDB.Orders.FindAsync(order.Id);
            if (existingOrder != null)
            {
                existingOrder.UserId = order.UserId;
                existingOrder.TotalAmount = order.TotalAmount;
                existingOrder.OrderDate = order.OrderDate;
                existingOrder.Status = order.Status;
                existingOrder.ShippingAddress = order.ShippingAddress;
                existingOrder.BillingAddress = order.BillingAddress;
                 await aPPDB.SaveChangesAsync();
            }
            else
            {
                throw new KeyNotFoundException($"Order with ID {order.Id} not found.");
            }
        }
    }
}
