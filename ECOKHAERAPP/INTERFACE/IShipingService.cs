using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  ECOKHAERAPP.INTERFACE
{
	public interface IShipingService
	{
 	 Task<bool> SchedulePickupAsync(int orderId, string address, DateTime pickupDate);
        Task<bool> TrackShipmentAsync(int shipmentId);
        Task<bool> UpdateDeliveryStatusAsync(int shipmentId, string status);
        Task<string?> GetDeliveryStatusAsync(int shipmentId);
        Task<List<string>?> GetAllShipmentsAsync(int userId);
        Task<List<string>?> GetAllShipmentsAsync();
        Task<bool> isrealshipmentAsync(int shipmentId, int userId);
        Task<bool> isrealshipmentAsync(int shipmentId, Order order);
        Task<bool> AddShippingAddressAsync(int orderId, string address, string city, string postalCode, string country);
    }
}
