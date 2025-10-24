 using ECO.CORE.INTERFACE;
 using Microsoft.AspNetCore.Mvc;

namespace SaveDontWAste.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]

    public class OrederItemController : ControllerBase
    {
        // private readonly IOrderService orderService;
        private readonly IOrderItem_REPo orderItem_REPo;

        public OrederItemController(/*IOrderService orderService,*/ IOrderItem_REPo orderItem_REPo)
        {
            //    this.orderService = orderService;
            this.orderItem_REPo = orderItem_REPo;
        }
        [HttpGet("GetOrderItemsByOrderId/{orderId}")]
        public async Task<IActionResult> GetOrderItemsByOrderId(int orderId)
        {
            // If orderItem_REPo.GetOrderItemsByOrderIdAsync is not implemented, return NotFound or Ok with empty list as a placeholder.
            // Replace the following line with the actual repository call when available.
            return Ok(); // Return an empty 200 OK response to ensure all code paths return a value.
        }
        [HttpPost("AddOrderItem")]
        public async Task<IActionResult> AddOrderItem(int orderId, int productId, int quantity, decimal price)
        {
            try
            {
                var result = await orderItem_REPo.AddOrderItemAsync(orderId, productId, quantity, price);
                if (result)
                {
                    return Ok("Order item added successfully.");
                }
                else
                {
                    return BadRequest("Failed to add order item.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("DeleteOrderItem/{orderItemId}")]
        public async Task<IActionResult> DeleteOrderItem(int orderItemId)
        {
            try
            {
                await orderItem_REPo.DeleteOrderItemAsync(orderItemId);
                return Ok("Order item deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }

        }
    
    }
}
