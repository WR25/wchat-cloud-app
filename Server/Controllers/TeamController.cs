using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappBusiness.CloudApi.Webhook;
using WhatsappCloudApp.Server.Service.JWT;
using WhatsappCloudApp.Server.Service.NewFolder;
using WhatsappCloudApp.Service.User_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class TeamController : ControllerBase
    {
        private readonly ITeamService _service;
        private readonly IUserService _userService;
        private readonly ReadCookies _readCookies;

        public TeamController(ITeamService service,IUserService userService,ReadCookies readCookies)
        {
            _service = service;
            _userService = userService;
            _readCookies = readCookies;

        }
        [Authorize(Roles = "isAdmin")]
        [HttpGet]
        public async Task<ActionResult<List<Team>>> GetTeams()
        {
            _readCookies.ReadTokenFromCookies( );
            return Ok(await _service.GetTeams());
        }
        [HttpGet("user")]
        public async Task<ActionResult<List<Team>>> GetTeamsUserIn()
        {
            var identity = HttpContext.User.Identity as System.Security.Claims.ClaimsIdentity;
            var id = identity.FindFirst("id")?.Value;
            if (id == null)
                return BadRequest("something wrong");
            return Ok(await _service.GetTeamsUserIn(int.Parse(id)));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult>GetTeam(int id)
        {
            var idtoken = _readCookies.GetIdFromToken();

            var result=await _service.GetTeamById(id);
            if (result == null)
                return NotFound("this team not found");
            if(_readCookies.GetRoleFromToken() == "isEmploy")
            if(result.Users.Where(x => x.Id == int.Parse(idtoken)).FirstOrDefault()==null )
                return BadRequest("you are not in this team");
            return Ok(result);
        }
        [Authorize(Roles = "isAdmin")]
        [HttpPut]
        public async Task<IActionResult> UpdateTeam(TeamDTO teamDTO)
        {
            
            var result= await _service.UpdateTeam(teamDTO);
            if (result == null)
                return BadRequest();
            return Ok(result);
            
        }
        //[HttpPost]
        //public async Task<IActionResult> AddTeam([FromBody] Team team)
        //{
        //    var result=await _service.AddTeam(team);
        //    if (result == null)
        //        return BadRequest("something worng");
        //    return Ok(result);
        //}
        [Authorize(Roles = "isAdmin")]
        [HttpPost]
        public async Task<IActionResult> AddTeam( TeamDTO teamDTO)
        {

            var result = await _service.AddTeam(teamDTO);
            if (result == null)
                return BadRequest();
            return Ok(result);
        }

        [Authorize(Roles = "isAdmin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<List<Team>>> DeleteTeam(int id)
        {
            var result = await _service.DeleteTeam(id);
            if (result == null)
                return BadRequest("something wrong");
            return Ok(result);
        }


        
    }
}
