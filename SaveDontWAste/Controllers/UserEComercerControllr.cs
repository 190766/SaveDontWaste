using ECO.CORE.ENTITY;
using ECO.CORE.INTERFACE;
using ECOKHAERAPP.INTERFACE;
 using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace SaveDontWAste.Controllers
{
    //[Route("api/[controller]")]
    //[ApiController]

    public class UserEComercerControllr : ControllerBase
    {
        private readonly IUserEcomercerSERV userEcomercerSERV;
        private readonly IUserEComercerrepo userEComercerrepo;
        public UserEComercerControllr(IUserEComercerrepo userEComercerrepo, IUserEcomercerSERV userEcomercerSERV)
        {
            this.userEComercerrepo = userEComercerrepo;
            this.userEcomercerSERV = userEcomercerSERV;
        }
        [HttpPost("RegisterEComercerUser")]
        public async Task<IActionResult> RegisterEComercerUser([FromBody] Userecomercer userEcomercerHelper)
        {
            var result = await userEcomercerSERV.RegisterEComercerUserAsync(userEcomercerHelper.name, userEcomercerHelper.email, userEcomercerHelper.password, userEcomercerHelper.numberphone, userEcomercerHelper.address);
            if (result)
            {
                return Ok("E-Commerce User registered successfully.");
            }
            return BadRequest("Registration failed.");



        }
        [HttpDelete("UnregisterEComercerUser/{email}")]
        public async Task<IActionResult> UnregisterEComercerUser(string email)
        {
            var result = await userEcomercerSERV.UnregisterEComercerUserAsync(email);
            if (result)
            {
                return Ok("E-Commerce User unregistered successfully.");
            }
            return NotFound("E-Commerce User not found.");
        }
        [HttpGet("TestEComercerUser")]
        public IActionResult TestEComercerUser()
        {
            return Ok("E-Commerce User Controller is working!");
        }
    }
}
