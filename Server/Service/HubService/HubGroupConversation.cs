using Microsoft.AspNetCore.SignalR;
using Polly;
using System.Linq;
using WhatsappCloudApp.Server.Service.Conversation_Service;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Shared;
using tmplt=WhatsappCloudApp.Server.Service.Template_Service.ITemplateService;
using static WhatsappCloudApp.Shared.WhatsappTemplateRecord;
using Radzen.Blazor;


namespace WhatsappCloudApp.Server.Service.HubService
{
    //fix code please 
    public class HubGroupConversation : Hub
    {
        private readonly IConversationService _conversationService;
        private readonly tmplt _tmplt;

        public HubGroupConversation(IConversationService conversationService,tmplt tmplt)
        {
            _conversationService = conversationService;
            _tmplt = tmplt;
        }
        //key context.connectionId and value username
        static Dictionary<string, string> Users = new Dictionary<string, string>();
        //key Conversationid and value list of users
        private static Dictionary<string, List<string>> groupUsers = new Dictionary<string, List<string>>();

        public override async Task OnConnectedAsync()
        {

            string username = Context.GetHttpContext().Request.Query["username"];
            if (!string.IsNullOrEmpty(username)) { 
                Users[Context.ConnectionId] = username;
            }
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            try
            {
                var user = Users[Context.ConnectionId];
                var teamname = groupUsers.Where(x => x.Value.Contains(user)).Select(x => x.Key).FirstOrDefault();
                if (teamname != null)
                {
                    await LeavingTeam(teamname);
                }
                await LeavingTeamList();
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public async Task SendMessage(Message message)
        {
            var user = Users.FirstOrDefault(x => x.Key == Context.ConnectionId).Value;
            if (user != null)
                await Clients.All.SendAsync("resive", user, message);
        }


        public async Task JoinTeam(string teamname)
        {


            var user = Users[Context.ConnectionId];
            if (groupUsers.Where(x => x.Value.Contains(user)).Any())
            {
                await LeavingTeam(groupUsers.Where(x => x.Value.Contains(user)).Select(x => x.Key).First());
            }
            string username = Users[Context.ConnectionId];
            await Groups.AddToGroupAsync(Context.ConnectionId, teamname);

            if (!groupUsers.ContainsKey(teamname))
            {
                groupUsers[teamname] = new List<string>();
            }

            groupUsers[teamname].Add(username);

            foreach (var r in groupUsers[teamname])
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(teamname + ":" + r);
                Console.ResetColor();
            }
            await GetUsers(teamname);
        }


        public async Task LeavingTeam(string teamname)
        {
            if (teamname == null) return; // Early return if teamname is null

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, teamname);
            string username = Users[Context.ConnectionId];
            if (groupUsers.ContainsKey(teamname))
            {
                groupUsers[teamname].Remove(username);

                if (groupUsers[teamname].Count == 0)
                {
                    groupUsers.Remove(teamname);
                }
            }
            await GetUsers(teamname); // Consider checking if teamname is valid before calling
        }
        public async Task SendMessageToTeam( Message message)
        {
            var user = Users.FirstOrDefault(x => x.Key == Context.ConnectionId).Value;

            message = await _conversationService.AddMessageinConversationHub(message);
            var id=groupUsers.Where(x => x.Value.Contains(user)).Select(x => x.Key).First();
            await Clients.Group(id).SendAsync("resive", message);
            await Clients.Group(message.From).SendAsync("resivelist", message);
        }

        public async Task SendMedia(MediaResponeForWtp mediaResponeForWtp)
        {
            var message = await _conversationService.AddMessageMediainConversationHub(mediaResponeForWtp);
            var user = Users.FirstOrDefault(x => x.Key == Context.ConnectionId).Value;

            
            var id = groupUsers.Where(x => x.Value.Contains(user)).Select(x => x.Key).First();
            await Clients.Group(id).SendAsync("resive", message);
            await Clients.Group(message.From).SendAsync("resivelist", message);
        }
        // ...

        public async Task GetUsers(string groupName)
        {
            try
            {
                var result = groupUsers[groupName];
                await Clients.Group(groupName).SendAsync("ListUser", result);
                
            }
            catch (Exception)
            {
                // Handle exception
            }
        }
        public async Task sendmessageexcel(List<Contact> contacts, Message message)
        {
            var messages = await _conversationService.AddMessagesExcel(contacts, message);
            foreach (var c in messages)
            {
                await Clients.Group(message.From).SendAsync("resivelist", c);
            }
        }
        public async Task sendmediaexcel(List<Contact> contacts, MediaResponeForWtp mediaResponeForWtp)
        {
            foreach (var c in contacts)
            {
                mediaResponeForWtp.to = c.Phones.FirstOrDefault().Numberphone;
                var message = await _conversationService.AddMessageMediainConversationHub(mediaResponeForWtp);
                await Clients.Group(message.From).SendAsync("resivelist", message);
            }
        }


        public async Task sendTemplateMessage(List<Contact> contacts,SendWhatsAppPayload whatsappTemplateRecord,string id)
        {
            foreach (var c in contacts)
            {
                if (whatsappTemplateRecord.SendText == null)
                {
                    whatsappTemplateRecord.SendText = new WhatsappTemplateRecord.SendTextPayload { ToNum = c.Phones.FirstOrDefault().Numberphone };

                }

                

                await _tmplt.SendWhatsApp_MediaAsync(whatsappTemplateRecord, id);
            }
            
        }

        public async Task Leaveteamgroup()
        {
            var user = Users.FirstOrDefault(x => x.Key == Context.ConnectionId).Value;
            await LeavingTeam(groupUsers.Where(x => x.Value.Contains(user)).Select(x => x.Key).First());
        }






        //list
        public async Task JoinTeamList(string whatsappid)
        {

            Users[Context.ConnectionId] = whatsappid;
            await Groups.AddToGroupAsync(Context.ConnectionId, whatsappid);
        }
        public async Task LeavingTeamList()
        {
            var whatsappid = Users[Context.ConnectionId];
            Users.Remove(Context.ConnectionId);

            await Groups.RemoveFromGroupAsync(Context.ConnectionId, whatsappid);
        }
        public async Task SendMessageToTeamList(Message message)
        {
            await Clients.Group(message.From).SendAsync("resivelist", message);
        }


    }
}
