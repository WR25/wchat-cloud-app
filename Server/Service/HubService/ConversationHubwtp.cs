using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Polly;
using WhatsappBusiness.CloudApi.Messages.Requests;

using WhatsappCloudApp.Server.Service.Conversation_Service;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.HubService
{
    public class ConversationHubwtp:Hub
    {
        private readonly IConversationService _conversationService;
        private readonly IMetaService _metaService;

        public ConversationHubwtp(IConversationService conversationService,IMetaService metaService)
        {
            _conversationService = conversationService;
            _metaService = metaService;
        }
        public static Dictionary<string, string> Users = new Dictionary<string, string>();
        

        public override async Task OnConnectedAsync()
        {
            string username = Context.GetHttpContext().Request.Query["username"];

            string conv = Context.GetHttpContext().Request.Query["conv"];
            

            Users.Add(Context.ConnectionId, username);
            await inConversation(username,conv);
            await base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            string username = Users.FirstOrDefault(u => u.Key == Context.ConnectionId).Value;
            await LeftConversation(username);
            //await SendMessage(string.Empty, username + "left");

        }
        public async Task SendMessage(string user, Message message)
        {
       
                message = await _conversationService.AddMessageinConversationHub(message);
           
            
            await Clients.All.SendAsync("ReiveMessagegg", user, message);
            
        }
        public async Task SendMedia(MediaResponeForWtp mediaResponeForWtp)
        {
            var message=await _conversationService.AddMessageMediainConversationHub(mediaResponeForWtp);
            Console.WriteLine(message.IdMedia);
            await Clients.All.SendAsync("resivemedia", message.From, message);
        }

        public async Task inConversation(string user,string id)
        {
           
            await Clients.All.SendAsync("UserConnected", user, id);
        }
        public async Task LeftConversation(string user,string id="")
        {
           
            await Clients.All.SendAsync("leftconversation", user, id);
        }
        public async Task resivemessage(string to,Message message)
        {
            await Clients.All.SendAsync("resive", to, message);
        }
        public async Task sendmessageexcel(List<Contact>contacts,Message message)
        {
            var messages=await _conversationService.AddMessagesExcel(contacts,message);
            foreach (var c in messages)
            {
                await Clients.All.SendAsync("ReiveMessagegg", " ", c);
            }
        }

        
    }
}
