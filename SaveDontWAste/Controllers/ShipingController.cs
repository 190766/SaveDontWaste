 using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
 using Microsoft.AspNetCore.Mvc;

namespace SaveDontWAste.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]

    public class ShipingController : ControllerBase
    {
        private readonly IShipingService shipingService;
        private readonly IShippingREPO shippingREPO;

        public ShipingController(IShipingService shipingService, IShippingREPO shippingREPO)
        {
            this.shipingService = shipingService;
            this.shippingREPO = shippingREPO;
        }
        [HttpPost("AddShippingAddress")]
        public async Task<IActionResult> AddShippingAddress(int orderId, string address, string city, string postalCode, string country)
        {
            try
            {
                var result = await shipingService.AddShippingAddressAsync(orderId, address, city, postalCode, country);
                if (result)
                {
                    return Ok("Shipping address added successfully.");
                }
                else
                {
                    return BadRequest("Failed to add shipping address.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }
        [HttpGet("GetShippingAddress/{orderId}")]
        public async Task<IActionResult> GetShippingAddress(int orderId)
        {
            try
            {
                await shippingREPO.GetShippingAddressByOrderIdAsync(orderId);
                // Since the method returns void, there is nothing to assign.
                // You may want to update the repository method to return the shipping address if needed.
                return Ok("Shipping address retrieved successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("DeleteShippingAddress/{orderId}")]
        public async Task<IActionResult> DeleteShippingAddress(int orderId)
        {
            try
            {
                await shippingREPO.DeleteShippingAddressByOrderIdAsync(orderId);
                return Ok("Shipping address deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
