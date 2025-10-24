using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
using Microsoft.AspNetCore.Mvc;

namespace SaveDontWAste.Controllers 
{
    //[Route("api/[controller]")]
    //[ApiController]

    public class LGUSERORPH : ControllerBase
    {
        private readonly ILGORPH lGORPH;
        private readonly ILGUSERORPH lGUSERORPH;

        public LGUSERORPH(ILGORPH lGORPH, ILGUSERORPH lGUSERORPH)
        {
            this.lGORPH = lGORPH;
            this.lGUSERORPH = lGUSERORPH;
        }
        [HttpPost("RegisterLGUUser")]
        public async Task<IActionResult> RegisterLGUUser([FromBody] Userophanagehelper lGUSERORPHHelper)
        {
            var result = await lGUSERORPH.RegisterLGUUserAsync( lGUSERORPHHelper.Name, lGUSERORPHHelper.Email, lGUSERORPHHelper.Password, lGUSERORPHHelper.phonenumber, lGUSERORPHHelper.Name);
            if (result)
            {
                return Ok("LGU User registered successfully.");
            }
            return BadRequest("Registration failed.");
        }
        [HttpDelete("UnregisterLGUUser/{email}")]
        public async Task<IActionResult> UnregisterLGUUser(string email)
        {
            var result = await lGUSERORPH.RegisterLGUUserAsync(email);
            if (result)
            {
                return Ok("LGU User unregistered successfully.");
            }
            return NotFound("LGU User not found.");
        }
        [HttpDelete("UnregisterLGUUserByPhone/{phonenumber}")]
        public async Task<IActionResult> UnregisterLGUUserByPhone(int phonenumber)
        {
            var result = await lGUSERORPH.UnregisterAsecomercer(phonenumber);
            if (result)
            {
                return Ok("LGU User unregistered successfully.");
            }
            return NotFound("LGU User not found.");
        }
        [HttpDelete("UnregisterLGUUser")]
        public async Task<IActionResult> UnregisterLGUUser([FromBody] Userophanagehelper lGUSERORPHHelper)
        {
            var result = await lGUSERORPH.RegisterLGUUserAsync(lGUSERORPHHelper.Email, lGUSERORPHHelper.phonenumber);
            if (result)
            {
                return Ok("LGU User unregistered successfully.");
            }
            return NotFound("LGU User not found.");




        }
        [HttpGet("TestLGUSERORPH")]
        public IActionResult TestLGUSERORPH()
        {
            return Ok("LGUSERORPH controller is working.");


        }
        [HttpGet("HealthCheck")]
        public IActionResult HealthCheck()
        {
            return Ok("LGUSERORPH controller is healthy.");
        }
    }
}
