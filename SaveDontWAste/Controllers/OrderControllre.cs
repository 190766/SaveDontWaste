using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
 using Microsoft.AspNetCore.Mvc;

namespace SaveDontWAste.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]

    public class OrderControllre : ControllerBase
    {
        private readonly IOrderService orderService;
        private readonly IOrderRepo orderRepo;
        public OrderControllre(IOrderService orderService, IOrderRepo orderRepo)
        {
            this.orderService = orderService;
            this.orderRepo = orderRepo;
        }
        [HttpPost("PlaceOrder")]
        public async Task<IActionResult> PlaceOrder([FromBody] Order orderHelper)
        {
            var result = await orderService.PlaceOrderAsync(orderHelper.CustomerId, orderHelper.ProductId, orderHelper.TotalAmountamount);
            if (result)
            {
                return Ok("Order placed successfully.");
            }
            return BadRequest("Failed to place order.");
        }
        [HttpGet("GetOrderDetails/{orderId}")]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            await orderService.GetOrderDetailsAsync(orderId);
            // Since GetOrderDetailsAsync returns void, you cannot assign its result.
            // You need to decide what to return here. For now, return Ok().
            return Ok("Order details retrieved.");
        }
        [HttpGet("GetAllOrders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await orderService.GetAllOrdersAsync();
            return Ok(orders);
        }
        [HttpDelete("CancelOrder/{orderId}")]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var result = await orderService.CancelOrderAsync(orderId);
            if (result)
            {
                return Ok("Order canceled successfully.");
            }
            return NotFound("Order not found.");
        }




    }
}
