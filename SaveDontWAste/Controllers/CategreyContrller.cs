using ceo.infra.repos;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
using ECOKHAERAPP.SERVICE;
using Microsoft.AspNetCore.Mvc;

namespace SaveDontWAste.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategeryService categeryService;
        private readonly ICategoryREPO categoryREPO;
        public CategoryController(ICategeryService categoryService, ICategoryREPO categoryRepo)
        {
            this.categeryService = categoryService;
            this.categoryREPO = categoryRepo;
        }
        [HttpPost]
        public async Task<IActionResult> AddCategery(string name, string description)
        {
            try
            {
                var result = await categeryService.AddCategeryAsync(name, description);
                if (result)
                {
                    return Ok("Categery added successfully.");
                }
                else
                {
                    return BadRequest("Failed to add categery.");
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategreys()
        {
            try
            {
                // The method GetAllCategeryAsync returns void, which cannot be assigned to a variable.
                // You likely want to call the method that returns the categories.
                // Based on the interface, use GetAllCateogriesAsync instead.
                var categreys = await categoryREPO.GetAllCateogriesAsync();
                return Ok(categreys);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteCategery(int id)
        {
            try
            {
                await categeryService.DeleteCategeryAsync(id);
                return Ok("Categery deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPut]  
        public async Task<IActionResult> UpdateCategery(int id, [FromBody] ECO.CORE.ENTITY.Category updatedCategery)
        {
            try
            {
                var existingCategery = await categoryREPO.GetCategoryByIdAsync(id);
                if (existingCategery == null)
                {
                    return NotFound("Categery not found.");
                }
                // Update the properties of the existing categery
                existingCategery.Name = updatedCategery.Name;
                existingCategery.Description = updatedCategery.Description;
                existingCategery.ID = updatedCategery.ID;
                await categoryREPO.AddCategoryByAsync(existingCategery);
                return Ok("Categery updated successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


    }
}
