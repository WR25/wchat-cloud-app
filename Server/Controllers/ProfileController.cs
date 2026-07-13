using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappCloudApp.Service.User_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly IUserService _userService;

        public ProfileController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
         // Ensure this endpoint requires authentication
        public async Task<ActionResult<User>> GetProfile()
        {
            // Extract the user ID from the token using the "id" claim
            var identity = HttpContext.User.Identity as System.Security.Claims.ClaimsIdentity;
            if (identity != null)
            {
                var userIdClaim = identity.FindFirst("id"); 
                
                if (userIdClaim != null)
                {
                    var userId = userIdClaim.Value;
                    var result = await _userService.GetProfile(int.Parse(userId)); // Assuming GetUser accepts a userId parameter
                    if (result != null)
                    {
                        return Ok(result);
                    }
                    else
                    {
                        return NotFound();
                    }
                }
            }
            return BadRequest("User ID not found in token.");
        }
        [HttpPut]
        
        public async Task<ActionResult<User>>UpdateProfile(User? user)
        {
            var identity = HttpContext.User.Identity as System.Security.Claims.ClaimsIdentity;
            if (identity != null)
            {
                var userIdClaim = identity.FindFirst("id"); // Adjusted to match the claim key used when creating the token
                if (userIdClaim != null)
                {
                    var userId = userIdClaim.Value;

                    if (user.Id != int.Parse(userId))
                    {
                        return BadRequest("User ID in token does not match the user ID in the request body.");
                    }
                    await _userService.UpdatUser(user);
                    return Ok(user);

                }
            }
            return BadRequest("User ID not found in token.");
        }
    }
}
