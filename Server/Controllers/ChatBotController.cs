using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappCloudApp.Server.Service.ChatBot_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatBotController : ControllerBase
    {
        private readonly IChatBotService _chatBotService;

        public ChatBotController(IChatBotService chatBotService)
        {
            _chatBotService = chatBotService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChatBot>> Get(int id)
        {
            var result = await _chatBotService.GetChatBotAsync(id);

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ChatBot>> Post(ChatBot chatBot)
        {
            var result = await _chatBotService.AddChatBotAsync(chatBot);
            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult<ChatBot>> Put(ChatBot chatBot)
        {
            var result = await _chatBotService.UpdateChatBotAsync(chatBot);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _chatBotService.DeleteChatBotAsync(id);
            return Ok();
        }
    }
}
