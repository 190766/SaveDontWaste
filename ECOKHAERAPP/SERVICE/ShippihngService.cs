using AutoMapper;
using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  ECOKHAERAPP.SERVICE
{
    public class ShippihngService : IShipingService
    {
        private readonly  IShippingREPO shippingREPO;
        private readonly IMapper mapper;
        public ShippihngService(IShippingREPO shippingREPO)
        {
            this.shippingREPO = shippingREPO;
        }

        public Task<bool> AddShippingAddressAsync(int orderId, string address, string city, string postalCode, string country)
        {
            throw new NotImplementedException();
        }

        public async Task<List<string>?> GetAllShipmentsAsync(int userId)
        {
            var shipments = await shippingREPO.GetAllShipmentsAsync(userId);
            if (shipments != null)
            {
                return shipments.Select(s => s.ToString()).ToList();
            }
            return null;
        }

        public async Task<List<string>?> GetAllShipmentsAsync()
        {
            var shipments = await shippingREPO.GetAllShipmentsAsync();
            if (shipments != null)
            {
                return shipments.Select(s => s.ToString()).ToList();
            }
            return null;
        }

        public async Task<string?> GetDeliveryStatusAsync(int shipmentId)
        {
            // The repository method returns void, but we need a shipment object.
            // Change to use the correct method signature from IShippingREPO.
            // Use GetshipingByIdAsync instead of GetShipmentByIdAsync.
            var shipment = await shippingREPO.GetshipingByIdAsync(shipmentId);
            if (shipment != null)
            {
                return shipment.Status;
            }
            return null;
        }

        public async Task<bool> isrealshipmentAsync(int shipmentId, int userId)
        {
            return await shippingREPO.isrealshipmentAsync(shipmentId, userId);

        }

        public async Task<bool> isrealshipmentAsync(int shipmentId, Order order)
        {
            return await shippingREPO.isrealshipmentAsync(shipmentId, order);
        }

        public async Task<bool> SchedulePickupAsync(int orderId, string address, DateTime pickupDate)
        {
            return await shippingREPO.SchedulePickupAsync(orderId, address, pickupDate);
        }

        public async Task<bool> TrackShipmentAsync(int shipmentId)
        {
            return await shippingREPO.TrackShipmentAsync(shipmentId);
        }

        public async Task<bool> UpdateDeliveryStatusAsync(int shipmentId, string status)
        {
            return await shippingREPO.UpdateDeliveryStatusAsync(shipmentId, status);
        }
    }
}
