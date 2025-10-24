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
    public class OrderRepo : IOrderRepo
    {
        private readonly APPDB _context;
        public OrderRepo(APPDB context)
        {
            _context = context;
        }

        public async Task AddOrderByAsync(Order order)
        {
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
        }

        public Task<bool> CancelOrderAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteOrderByAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
            }



        }

        public async Task<IEnumerable<Order>> GetAllOrdersAsync()
        {
            return await Task.FromResult(_context.Orders.ToList());

        }

        public Task<IEnumerable<Order>> GetAllOrdersAsync(int userId)
        {
            throw new NotImplementedException();
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders.FindAsync(id);
        }

        public async Task<bool> isrealorderAsync(int orderId, int userId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null && order.UserId == userId)
            {
                return true;
            }
            return false;

        }

        public async Task<bool> PlaceOrderAsync(int userId, int productId, int quantity)
        {
            var order = new Order
            {
                UserId = userId,
                ProductId = productId,
                Quantity = quantity,
                OrderDate = DateTime.UtcNow,
                Status = "Pending"
            };
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task UpdateOrderByAsync(Order order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order != null)
            {
                order.Status = status;
                _context.Orders.Update(order);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        async Task<IEnumerable<object>> IOrderRepo.GetAllOrdersAsync()
        {
            return await Task.FromResult(_context.Orders.ToList());

        }
    }
}
