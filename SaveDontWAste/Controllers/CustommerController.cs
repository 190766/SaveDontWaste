using ceo.infra.repos;
using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
 using Microsoft.AspNetCore.Mvc;

namespace SaveDontWAste.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]

    public class CustommerController : ControllerBase
    {
       private readonly ICustommerService custommerService;
        private readonly ICustommerRepo custommerRepo;  
         public CustommerController(ICustommerService custommerService, ICustommerRepo custommerRepo)
        {
            this.custommerService = custommerService;
            this.custommerRepo = custommerRepo;
        }
        [HttpDelete("DeleteCustomer/{customerId}")]
        public async Task<IActionResult> DeleteCustomer(int customerId)
        {
            var result = await custommerService.DeleteCustomerAsync(customerId);
            if (result)
            {
                return Ok("Customer deleted successfully.");
            }
            return NotFound("Customer not found.");
        }
        [HttpGet("GetCustomerDetails/{customerId}")]
            public async Task<IActionResult> GetCustomerDetails(int customerId)
        {
            var customerDetails = await custommerService.GetCustomerDetailsAsync(customerId);
            if (customerDetails != null)
            {
                return Ok(customerDetails);
            }
            return NotFound("Customer not found.");
        }
        [HttpGet("GetAllCustomers")]
        public async Task<IActionResult> GetAllCustomers()
        {
            var customers = await custommerService.GetAllCustomersAsync();
            return Ok(customers);
        }
        [HttpGet("SearchCustomers")]    
        public async Task<IActionResult> SearchCustomers([FromQuery] string searchTerm)
        {
            var customers = await custommerService.SearchCustomersAsync(searchTerm);
            return Ok(customers);
        }
        [HttpPost("RegisterCustomer")]
        public async Task<IActionResult> RegisterCustomer([FromBody] Userophanagehelper userophanagehelper)
        {
            var result = await custommerService.RegisterCustomerAsync(userophanagehelper.Name, userophanagehelper.Email, userophanagehelper.Password, userophanagehelper.phonenumber);
            if (result)
            {
                return Ok("Customer registered successfully.");
            }
            return BadRequest("Registration failed.");
        }
        [HttpPut("UpdateCustomer/{customerId}")]
        public async Task<IActionResult> UpdateCustomer(int customerId, [FromBody] Userophanagehelper userophanagehelper)
        {
            if (string.IsNullOrEmpty(userophanagehelper.Name) || string.IsNullOrEmpty(userophanagehelper.Email))
            {
                return BadRequest("Name and Email are required.");
            }
            var result = await custommerService.UpdateCustomerAsync(
                customerId,
                userophanagehelper.Name!,
                userophanagehelper.Email!,
                userophanagehelper.phonenumber.ToString()
            );
            if (result)
            {
                return Ok("Customer updated successfully.");
            }
            return NotFound("Customer not found.");
        }
        [HttpPost("IsRealCustomer/{customerId}")]
        public async Task<IActionResult> IsRealCustomer(int customerId, [FromBody] Userophanagehelper userophanagehelper)
        {
            var isReal = await custommerService.isrealcustomerAsync(customerId, userophanagehelper);
            return Ok(isReal);
        }
        [HttpPost("RegisterCustomerExtended")]
        public async Task<IActionResult> RegisterCustomerExtended([FromBody] Userophanagehelper userophanagehelper)
        {
            var result = await custommerService.RegisterCustomerAsync(userophanagehelper.Name, userophanagehelper.Email, userophanagehelper.Password, userophanagehelper.phonenumber);
            if (result)
            {
                return Ok("Customer registered successfully.");
            }
            return BadRequest("Registration failed.");
        }
    }
}
