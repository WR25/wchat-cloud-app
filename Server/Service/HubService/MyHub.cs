using Microsoft.AspNetCore.SignalR;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.HubService
{
    public class MyHub:Hub
    {
        public static Dictionary<string, int> Users=new Dictionary<string, int>();
        public override async Task OnConnectedAsync()
        {
            try
            {
                string username = Context.GetHttpContext().Request.Query["user"];
                if (!string.IsNullOrEmpty(username) && int.TryParse(username, out int userId))
                {
                    Users.Add(Context.ConnectionId, userId);
                    Console.WriteLine("User connected: " + username);
                }

                await base.OnConnectedAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
           // string username=Users.FirstOrDefault(u=>u.Key==Context.ConnectionId);
           Users.Remove(Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);

        }
        

        public async Task Notification( Message message)
        {
            await Clients.All.SendAsync("Notification", message);
        }

    }
}
