using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Polly;
using WhatsappBusiness.CloudApi.AccountMetrics;
using WhatsappBusiness.CloudApi.BusinessProfile.Requests;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Exceptions;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappBusiness.CloudApi.PhoneNumbers.Requests;
using WhatsappBusiness.CloudApi.Registration.Requests;
using WhatsappBusiness.CloudApi.Response;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.Conversation_Service;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Server.Service.QrMessage_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    
    public class MessageController : ControllerBase
    {
        private readonly DataContext _dataContext;
        private readonly IConversationService _conversationService;
        private readonly ITemplateService _templateService;
        private readonly IQrMessageService _qrMessageService;
        private readonly IMetaService _metaService;
        private readonly WhatsAppBusinessCloudApiConfig _whatsAppConfig;

        public MessageController(DataContext dataContext, IConversationService conversationService,
            ITemplateService templateService,IQrMessageService qrMessageService,IMetaService metaService,
            IOptions<WhatsAppBusinessCloudApiConfig> whatsAppConfig)
        {
            _dataContext = dataContext;
            _conversationService = conversationService;
            _templateService = templateService;
            _qrMessageService = qrMessageService;
            _metaService = metaService;
            _whatsAppConfig = whatsAppConfig.Value;
        }
        //[HttpGet]
        //public async Task<ActionResult<List<Message>>> Get(int page = 1, int pageSize = 10)
        //{
        //    var messages = await _dataContext.Messages
        //        .OrderBy(m => m.Id)
        //        .Skip((page - 1) * pageSize)
        //        .Take(pageSize)
        //        .ToListAsync();

        //    return messages;
        //}
        //[HttpPost]
        //public async Task<IActionResult> download(int id)
        //{

        //    var respone = await _dataContext.Messages.FirstAsync(x => x.Id == id);
        //    var memory = new MemoryStream(respone.data);
        //    return File(memory, respone.MimeType, respone.Filename);

        //}

        [HttpGet]
        public async Task<IActionResult> GetlistTemplate()
        {
            return Ok(await _templateService.GetAll());
        }
        [HttpGet("{tag}")]
        public async Task<IActionResult> GetTemplatewithTag(string tag)
        {
            var result = await _templateService.GetTemplateWhiteTage(tag);
            if (result == null) return BadRequest(result);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> AddTemplate(TemplateMessage message)
        {
            await _templateService.CreateAsync(message);
            return Ok(message);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            await _templateService.DeleteAsync(id);
            return Ok();
        }
        [HttpPut]
        public async Task<IActionResult> UpdateTemplate(TemplateMessage templateMessage)
        {
            var respone = await _templateService.UpdateAsync(templateMessage);
            if (respone == null) return BadRequest();
            return Ok(respone);
        }
        [HttpPost("QrMessage")]
        public async Task<IActionResult> AddQrmessage(QRMessage qRMessage)
        {
            var respone = await _qrMessageService.AddQrMessage(qRMessage);
            return Ok(respone);
        }
        [HttpGet("ListQrMessageWhatsapp")]
        public async Task<ActionResult<List<QRMessage>>> ListQrMessage()
        {
           var qRMessages = await _qrMessageService.GetListQrMessage();
            return Ok(qRMessages);
        }
        [HttpDelete("delateQrMessage/{id}")]
        public async Task<IActionResult> DelateQrMessage(int id)
        {
            await _qrMessageService.RemoveQrMessage(id);
            return Ok();
        }


        [HttpPost("getalltemplatew")]
        public async Task<IActionResult> testgg()
        {
            await _metaService.configWhat(_whatsAppConfig.WhatsAppBusinessPhoneNumberId);
           var result= await _metaService._businessClient.GetAllTemplatesAsync(_whatsAppConfig.WhatsAppBusinessAccountId);
            var hh=await _metaService._businessClient.GetTemplateByIdAsync("460866032998786");
            return Ok(result);
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register()
        {
            await _metaService.configWhat(_whatsAppConfig.WhatsAppBusinessPhoneNumberId);
            RegisterPhoneRequest registerPhoneRequest = new RegisterPhoneRequest();
            registerPhoneRequest.Pin = "123456";
            
            var result = await _metaService._businessClient.RegisterWhatsAppBusinessPhoneNumberAsync(registerPhoneRequest);
            return Ok(result);
        }
        [HttpPost("Create template")]
        public async Task<IActionResult> GetAllPhone(BaseCreateTemplateMessageRequest baseCreateTemplateMessageRequest)
        {
            await _metaService.configWhat(_whatsAppConfig.WhatsAppBusinessPhoneNumberId);
            //BaseCreateTemplateMessageRequest baseCreateTemplateMessageRequest = new BaseCreateTemplateMessageRequest();
            baseCreateTemplateMessageRequest.Name = "test2";

            baseCreateTemplateMessageRequest.Language = LanguageCode.English;

            baseCreateTemplateMessageRequest.Category = "UTILITY";
            baseCreateTemplateMessageRequest.Components = new List<object>
            {
                new
            {

                    type = "BODY",
                    text = "Shop now through  and use codeto get {{1}} off of all merchandise.",
                    example = new
                    {
                        body_text=new List<List<string>>
                        {
                            new List<string>
                            {
                                "Shop now through "
                                
                            }

                        }
                    }
            }
            };

            try
            { 
                var result = await _metaService._businessClient.CreateTemplateMessageAsync(_whatsAppConfig.WhatsAppBusinessAccountId, baseCreateTemplateMessageRequest);
                return Ok(result);
            }
            catch (WhatsappBusinessCloudAPIException ex)
            {
                return BadRequest(ex.Message);
            }
            
        }
        [HttpPost("GetAllPhone")]
        public async Task<IActionResult> GetAllPhone0()
        {
            try { 
            await _metaService.configWhat(_whatsAppConfig.WhatsAppBusinessPhoneNumberId);
           // var result = await _metaService._businessClient.GetBusinessProfileIdAsync(_whatsAppConfig.WhatsAppBusinessPhoneNumberId);
            var gg= _metaService._businessClient.GetAllTemplates(_whatsAppConfig.WhatsAppBusinessAccountId);
                return Ok(gg);
            }
            catch (WhatsappBusinessCloudAPIException ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }

}

