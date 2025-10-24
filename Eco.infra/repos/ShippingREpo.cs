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
    public class ShippingREpo : IShippingREPO
    {
        private readonly APPDB aPPDB;
        public ShippingREpo(APPDB aPPDB)
        {
            this.aPPDB = aPPDB;
        }

        public async Task AddshipingAsync(int id, Order order, string username)
        {
            var shipping = new Shipping1
            {
                OrderId = id,
                address = order.ShippingAddress,
                PickupDate = DateTime.Now.AddDays(2), // Example pickup date
                Status = "Scheduled",
                CreatedBy = username,
                CreatedAt = DateTime.Now
            };
          //  await aPPDB.Shippings.AddAsync(shipping);
            await aPPDB.SaveChangesAsync();
        }

        public Task DeleteShippingAddressByOrderIdAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Shipping1>> GetAllshipingAsync()
        {
            // Use Set<Shipping1>() to get the correct DbSet since aPPDB.Shippings is of type object
            return await Task.FromResult(aPPDB.Set<Shipping1>().ToList());
        }

        public async Task<IEnumerable<object>> GetAllShipmentsAsync(int userId)
         {
            var shipments = from shipping in aPPDB.Set<Shipping1>()
                            join order in aPPDB.Orders on shipping.OrderId equals order.Id
                            where order.CustomerId == userId
                            select new
                            {
                                ShippingId = shipping.ID,
                                OrderId = order.Id,
                                shipping.address,
                                shipping.PickupDate,
                                shipping.Status,
                                shipping.CreatedAt
                            };
            return await Task.FromResult(shipments.ToList<object>());
        }

        public async Task<IEnumerable<object>> GetAllShipmentsAsync()
        {
            var shipments = from shipping in aPPDB.Set<Shipping1>()
                            join order in aPPDB.Orders on shipping.OrderId equals order.Id
                            select new
                            {
                                ShippingId = shipping.ID,
                                OrderId = order.Id,
                                shipping.address,
                                shipping.PickupDate,
                                shipping.Status,
                                shipping.CreatedAt
                            };
            return await Task.FromResult(shipments.ToList<object>());
        }

        public async Task getshipingAsync(int id)
        {
            var shipping = await aPPDB.Set<Shipping1>().FindAsync(id);
            if (shipping == null)
            {
                throw new Exception("Shipping record not found.");
            }
        }

        public async Task<Shipping1?> GetshipingByIdAsync(int id)
        {
            return await aPPDB.Set<Shipping1>().FindAsync(id);
        }

        public async Task GetShipmentByIdAsync(int shipmentId)
        {
            var shipping = await aPPDB.Set<Shipping1>().FindAsync(shipmentId);
            if (shipping == null)
            {
                throw new Exception("Shipping record not found.");
            }
        }

        public Task GetShippingAddressByOrderIdAsync(int orderId)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> isrealshipmentAsync(int shipmentId, int userId)
        {
            var shipping = await aPPDB.Set<Shipping1>().FindAsync(shipmentId);
            if (shipping == null)
            {
                return false;
            }
            var order = await aPPDB.Orders.FindAsync(shipping.OrderId);
            if (order == null || order.CustomerId != userId)
            {
                return false;
            }
            return true;
        }

        public Task<bool> isrealshipmentAsync(int shipmentId, Order order)
        {
            throw new NotImplementedException();
        }

        public async Task RemoveshipingAsync(int id)
        {
            var shipping = await aPPDB.Set<Shipping1>().FindAsync(id);
            if (shipping != null)
            {
                aPPDB.Set<Shipping1>().Remove(shipping);
                await aPPDB.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Shipping record not found.");
            }
        }

        public async Task<bool> SchedulePickupAsync(int orderId, string address, DateTime pickupDate)
        {
            var shipping = new Shipping1
            {
                OrderId = orderId,
                address = address,
                PickupDate = pickupDate,
                Status = "Scheduled",
                CreatedAt = DateTime.Now
            };
            await aPPDB.Set<Shipping1>().AddAsync(shipping);
            await aPPDB.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TrackShipmentAsync(int shipmentId)
        {
            var shipping = await aPPDB.Set<Shipping1>().FindAsync(shipmentId);
            return shipping != null;
        }

        public async Task<bool> UpdateDeliveryStatusAsync(int shipmentId, string status)
        {
            var shipping = await aPPDB.Set<Shipping1>().FindAsync(shipmentId);
            if (shipping != null)
            {
                shipping.Status = status;
                aPPDB.Set<Shipping1>().Update(shipping);
                await aPPDB.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task UpdateshipingAsync(int id, Order order, string username)
        {
            var shipping = await aPPDB.Set<Shipping1>().FindAsync(id);
            if (shipping != null)
            {
                shipping.address = order.ShippingAddress;
                shipping.UpdatedBy = username;
                shipping.UpdatedAt = DateTime.Now;
                aPPDB.Set<Shipping1>().Update(shipping);
                await aPPDB.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Shipping record not found.");
            }
        }
    }
}
