using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Service.Template_Service;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Shared;
using static WhatsappCloudApp.Shared.WhatsappTemplateRecord;
using System.Management;
using WhatsappCloudApp.Server.Service.NewFolder;
using WhatsappCloudApp.Server.Service.HubService;
using Microsoft.AspNetCore.SignalR;
using System.Linq;
using WhatsappCloudApp.Server.Service.Ai_Services;
using WhatsappCloudApp.Server.Service.Conversation_Service;
using ITemplateService = WhatsappCloudApp.Server.Service.Template_Service.ITemplateService;


namespace WhatsappCloudApp.Server.Service.ChatBot_Service
{
    public class ChatBotService : IChatBotService
    {
        private readonly DataContext _dataContext;
        private readonly ITemplateService _templateService;
        private readonly IAIService aiService;
        private readonly IConversationService conversationService;
        private readonly ITeamService _teamService;
        private readonly IHubContext<MyHub> hub;

        public ChatBotService(DataContext dataContext, ITemplateService templateService,
            IAIService aiService, IConversationService conversationService,
            ITeamService teamService,IHubContext<MyHub> hub)
        {
            _dataContext = dataContext;
            _templateService = templateService;
            this.aiService = aiService;
            this.conversationService = conversationService;
            _teamService = teamService;
            this.hub = hub;
        }

        public async Task<ChatBot> AddChatBotAsync(ChatBot chatBot)
        {
            // Verify the chatBot object before adding
            
            // Add the chatBot to the data context
            _dataContext.ChatBots.Add(chatBot);
            await _dataContext.SaveChangesAsync();

            return chatBot;
        }

        public async Task<bool> AutoAnswer(Message message)
        {
            if (!message.Body.Contains("support"))
            {
                var message1 = new Message();
                message1.Body = aiService.GetResponse(message.Body);
                message1.From = message.To;
                message1.To = message.From;

                var resultmessage= await conversationService.AddMessageinConversationHub(message1);

            }
            var result = await _dataContext.ChatBots.Include("AutoAnswers").Where(x => x.IdWhatsapp == message.To).FirstOrDefaultAsync();
            if (result != null)
            {
                var answer = result.AutoAnswers.Where(a => a.Key.Contains(message.Body)).FirstOrDefault();
                if (answer!=null)
                {
                    

                    SendWhatsAppPayload whatsappTemplateRecord = new SendWhatsAppPayload();
                    whatsappTemplateRecord.Template = new WhatsappTemplateRecord.WhatsappTemplate { Code = answer.Code, Name = answer.Value };
                    whatsappTemplateRecord.SendText = new WhatsappTemplateRecord.SendTextPayload { ToNum = message.From };
                    await _templateService.SendWhatsApp_MediaAsync(whatsappTemplateRecord, message.To);
                    return true;
                }
               
                
            }

            try
            {
                var team = await _teamService.GetTeamById(result.idTeam);

            if (team != null)
            {
                
                    foreach (var user in MyHub.Users)
                    {

                        if (team.Users.Where(x => x.Id == user.Value).FirstOrDefault() != null)
                        {
                            await hub.Clients.Client(user.Key).SendAsync("Notification", message);
                        }
                    }
                
                
            }
            }
            catch { }
            return false;
            // Rest of the code...
        }

        public async Task DeleteChatBotAsync(int id)
        {
            var result=await _dataContext.ChatBots.Where(x => x.idTeam == id).FirstOrDefaultAsync();
            _dataContext.Remove(result);
            await _dataContext.SaveChangesAsync();
        }

        public async Task<ChatBot> GetChatBotAsync(int id)
        {
            return await _dataContext.ChatBots.Include("AutoAnswers").Where(x=>x.idTeam==id).FirstOrDefaultAsync();
        }

        public async Task<ChatBot> UpdateChatBotAsync(ChatBot chatBot)
        {
            // Check if there are any new AutoAnswers
            var newAutoAnswers = chatBot.AutoAnswers.Where(a => a.Id == 0 || a.Id == null).ToList();

            // Add new AutoAnswers to the database context
            foreach (var newAutoAnswer in newAutoAnswers)
            {
                _dataContext.AutoAnswers.Add(newAutoAnswer);
            }

            // Delete AutoAnswers that do not exist in the new chatBot
            var chat = await _dataContext.ChatBots.FirstOrDefaultAsync(x=>x.Id==chatBot.Id);
            foreach (var existingAutoAnswer in chat.AutoAnswers)
            {
                if (!chatBot.AutoAnswers.Any(a => a.Id == existingAutoAnswer.Id))
                {
                    _dataContext.AutoAnswers.Remove(existingAutoAnswer);
                }
            }

            // Mark the chatBot object as modified
            _dataContext.Update(chatBot);

            // Save the changes to the database
            await _dataContext.SaveChangesAsync();

            return chatBot;
        }
    }

}
