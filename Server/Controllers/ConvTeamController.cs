using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.JWT;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConvTeamController : ControllerBase
    {
        private readonly DataContext _dataContext;
        private readonly ReadCookies _readCookies;

        public ConvTeamController(DataContext dataContext, ReadCookies readCookies)
        {
            _dataContext = dataContext;
            _readCookies = readCookies;
        }

        [HttpGet]
        public async Task<ActionResult<List<ConvTeam>>> GetConvTeams()
        {
           
            
            int id = int.Parse(_readCookies.GetIdFromToken());
            var convTeams = await _dataContext.ConvTeams.Where(x => x.Users.Where(x => x.Id == id).Any()).Include("Messages").ToListAsync();
            Console.WriteLine(convTeams.Count);
            return Ok(convTeams);
        }
    }
}
