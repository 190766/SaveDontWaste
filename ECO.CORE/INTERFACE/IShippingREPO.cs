using ECO.CORE.ENTITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECO.CORE.INTERFACE
{
    public interface IShippingREPO
	{
		Task getshipingAsync(int id);
		Task AddshipingAsync(int id,Order order,string username);
		Task RemoveshipingAsync(int id);
		Task UpdateshipingAsync(int id, Order order, string username);
		Task<IEnumerable<Shipping1>> GetAllshipingAsync();
		Task<Shipping1?> GetshipingByIdAsync(int id);
		Task<bool> isrealshipmentAsync(int shipmentId, int userId);
        Task<IEnumerable<object>> GetAllShipmentsAsync(int userId);
        Task<IEnumerable<object>> GetAllShipmentsAsync();
        Task GetShipmentByIdAsync(int shipmentId);
        Task<bool> isrealshipmentAsync(int shipmentId, Order order);
        Task<bool> SchedulePickupAsync(int orderId, string address, DateTime pickupDate);
        Task<bool> TrackShipmentAsync(int shipmentId);
        Task<bool> UpdateDeliveryStatusAsync(int shipmentId, string status);
        Task GetShippingAddressByOrderIdAsync(int orderId);
        Task DeleteShippingAddressByOrderIdAsync(int orderId);
    }
}
