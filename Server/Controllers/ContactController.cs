using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappCloudApp.Server.Service.Contact_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "isEmploy, isAdmin")]
    public class ContactController : ControllerBase
    {
        private readonly IContactService _service;

        public ContactController(IContactService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<ActionResult<List<Contact>>> Get()
        {
            return Ok(await _service.GetAll());
        }
        [HttpPost("Search")]
        public async Task<IActionResult>Search([FromBody] string query)
        {
            var result=await _service.SearchContact(query);
            
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult>AddContact(ContactDTO contactDTO)
        {
            var result= await _service.AddContact(contactDTO);
            if(result==null)
            {
                return BadRequest("something wrong");

            }
            return Ok(result );
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Contact>> GetContactbyId(int id)
        {
            var result = await _service.GetContact(id);
            if (result == null)
                return NotFound("not found");
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var result=await _service.DeleteContact(id);
            if (result == null)
                return BadRequest("not found");
            return Ok(result);
        }
        [HttpPut]
        public async Task<IActionResult>updateContact(ContactDTO contactDTO)
        {
            var result = await _service.UpdateContact(contactDTO);
            if (result == null)
                return NotFound("something wrong");
            return Ok(result);
        }
    }
}
