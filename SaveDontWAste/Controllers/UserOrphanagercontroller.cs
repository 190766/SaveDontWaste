 using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
 using Microsoft.AspNetCore.Mvc;

namespace SaveDontWAste.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]

    public class UserOrphanagercontroller : ControllerBase
    {
        private readonly IUserOrphanager userOrphanager;
        private readonly IUserORPHANRepo userORPHANRepo;
        public UserOrphanagercontroller(IUserOrphanager userOrphanager, IUserORPHANRepo userORPHANRepo)
        {
            this.userOrphanager = userOrphanager;
            this.userORPHANRepo = userORPHANRepo;
        }
        [HttpPost("AddUserOrphanage")]
        public async Task<IActionResult> AddUserOrphanage(int orphanageId, string name, string email, string phoneNumber , IFormFile formFile)
        {
            var result = await userOrphanager.AddUserOrphanageAsync(orphanageId, name, email, phoneNumber, formFile);
            if (result)
            {
                return Ok("User orphanage added successfully.");
            }
            return BadRequest("Failed to add user orphanage.");
        }
        [HttpDelete("DeleteUserOrphanage/{id}")]
        public async Task<IActionResult> DeleteUserOrphanage(int id)
        {
            try
            {
                await userORPHANRepo.DeleteUserOrphanageByIdAsync(id);
                return Ok("User orphanage deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }



        }
        [HttpGet("GetAllUserOrphanages")]
        public async Task<IActionResult> GetAllUserOrphanages()
        {
            try
            {
                await userORPHANRepo.GetAllUserOrphanagesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
