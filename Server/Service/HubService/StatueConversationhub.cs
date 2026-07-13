using Microsoft.AspNetCore.SignalR;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.HubService
{
    public class StatueConversationhub:Hub
    {
        public static Dictionary<string, string> Users = new Dictionary<string, string>();
        public override async Task OnConnectedAsync()
        {
            string username = Context.GetHttpContext().Request.Query["username"];
            string[] parts = username.Split('-');
            Users.Add(Context.ConnectionId, parts[0]);
            await inConversation(parts[0], parts[1]);
            await base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            string username = Users.FirstOrDefault(u => u.Key == Context.ConnectionId).Value;
            //await SendMessage(string.Empty, username + "left");

        }
        public async Task inConversation(string user, string id)
        {

            await Clients.All.SendAsync("UserConnected", user, id);
        }
        public async Task LeftConversation(string user, string id)
        {

            await Clients.All.SendAsync("leftconversation", user, id);
        }
    }
}
