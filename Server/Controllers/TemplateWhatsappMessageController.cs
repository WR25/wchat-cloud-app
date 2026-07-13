using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappCloudApp.Server.Service.Template_Service;
using static WhatsappCloudApp.Shared.WhatsappTemplateRecord;


namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TemplateWhatsappMessageController : ControllerBase
    {
        private readonly ITemplateService _templateService;

        public TemplateWhatsappMessageController(ITemplateService templateService)
        {
            _templateService = templateService;
        }
        [HttpGet("{whatsappid}")]
        public async Task<IActionResult> Getall(string whatsappid)
        {
            var result = await _templateService.GetAlltemplate(whatsappid);
            if (result == null)
                return BadRequest();

            return Ok(result);
        }
        //[HttpPost]
        //public async Task<IActionResult> gettemplate (string id)
        //{
        //    var result = await _templateService.GetTemplate(id);
        //    if (result == null)
        //        return BadRequest();

        //    return Ok(result);
        //}
        [HttpPost("{id}")]
        public async Task<IActionResult> AddTemplate(SendWhatsAppPayload templateMessage,string id)
        {
            var result = await _templateService.SendWhatsApp_MediaAsync(templateMessage,id);
            if (result == null)
                return BadRequest();

            return Ok(result);
        }
        

    }
}
