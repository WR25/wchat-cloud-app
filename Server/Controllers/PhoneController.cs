using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappCloudApp.Server.Service.Phone_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "isEmploy, isAdmin")]
    public class PhoneController : ControllerBase
    {
        private readonly IPhoneService _phoneService;

        public PhoneController(IPhoneService phoneService)
        {
            _phoneService = phoneService;
        }
        [HttpPost]
        public async Task<ActionResult<List<Phone>>> Post( Phone phone)
        {
            var result =await _phoneService.AddNewPhone(phone);
            if (result == null)
                return BadRequest("something wrong");
            return Ok(result);
        }
        [HttpPost("Addrange")]
        public async Task<ActionResult<List<Phone>>> addrange( List<Phone> phones)
        {
            var result = await _phoneService.AddRangePhones(phones);
            if (result == null) return BadRequest();
            return Ok(result);
        }
        [HttpPut]
        public async Task<ActionResult<List<Phone>>> Update(Phone phone)
        {
            var result=await _phoneService.UpdatePhone(phone);
            if(result == null)
                return BadRequest("something wrong");
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> deletephone(int id)
        {
            var result=await _phoneService.DeletePhone(id);
            if (result == null) return BadRequest();
            return Ok(result);
        }
        [HttpPost("Block")]
        public async Task<IActionResult>Blockphone(BlockDTO blockDTO)
        {
            var result=await _phoneService.BlockPhone(blockDTO);
            if(result==false) return BadRequest();
            return Ok(result);
        }
        [HttpPost("BlockContact")]
        public async Task<IActionResult>BlockContact(BlockDTO blockDTO)
        {
            var result = await _phoneService.BlockContact(blockDTO);
            if (result==false) return BadRequest();
            return Ok(result);

        }

        


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var result=await _phoneService.GetAllPhones();
            if (result == null) return BadRequest("something wrong");
            return Ok(result);
        }

        
    }
}
