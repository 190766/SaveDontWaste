using AutoMapper;
using ECO.CORE.INTERFACE;
using  ECOKHAERAPP.INTERFACE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  ECOKHAERAPP.SERVICE
{
    public class OrderSevice : IOrderService
    {
        private readonly IOrderRepo _orderRepo;
        private readonly IMapper mapper;
        public OrderSevice(IOrderRepo orderRepo)
        {
            _orderRepo = orderRepo;
        }
        public async Task<bool> CancelOrderAsync(int orderId)
        {
            return await _orderRepo.CancelOrderAsync(orderId);
        }

        public async Task<List<string>?> GetAllOrdersAsync(int userId)
        {
            var orders = await _orderRepo.GetAllOrdersAsync(userId);
            if (orders != null)
            {
                return orders.Select(o => o.ToString()).ToList();
            }
            return null;
        }

        public async Task<List<string>?> GetAllOrdersAsync()
        {
            var orders = await _orderRepo.GetAllOrdersAsync();
            if (orders != null)
            {
                return orders.Select(o => o.ToString()).ToList();
            }
            return null;
        }

        public Task GetOrderDetailsAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        public async Task<string?> GetOrderStatusAsync(int orderId)
        {
            var order = await _orderRepo.GetOrderByIdAsync(orderId);
            if (order != null)
            {
                return order.Status;
            }
            return null;
        }

        public async Task<bool> isrealorderAsync(int orderId, int userId)
        {
            return await _orderRepo.isrealorderAsync(orderId, userId);
        }

        public async Task<bool> PlaceOrderAsync(int userId, int productId, int quantity)
        {
            return await _orderRepo.PlaceOrderAsync(userId, productId, quantity);
        }

        public Task<bool> PlaceOrderAsync(int customerId, int productId, object totalAmountamount)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            return await _orderRepo.UpdateOrderStatusAsync(orderId, status);
        }
     }
}
