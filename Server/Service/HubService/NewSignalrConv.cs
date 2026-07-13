using Google.Apis.Drive.v3.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Polly;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Shared;
using User = WhatsappCloudApp.Shared.User;

namespace WhatsappCloudApp.Server.Service.HubService
{
    public class NewSignalrConv : Hub
    {
        static public Dictionary<string, User> ClientUser= new Dictionary<string, User>();
        static public Dictionary<string, List<User>> ClientConnection = new Dictionary<string, List<User>>();
        private readonly DataContext _dataContext;

        public NewSignalrConv(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public override async Task OnConnectedAsync()
        {
            string username = Context.GetHttpContext().Request.Query["iduser"];
            await ConnectUser(int.Parse(username));


        }
        public async Task SendMessage(Message message)
        {
            var convteam = await _dataContext.ConvTeams.FirstOrDefaultAsync(x => x.Id == int.Parse(message.To));
            convteam?.Messages.Add(message);
            await _dataContext.SaveChangesAsync();
            await Clients.Group(convteam.Id.ToString()).SendAsync("resive", message);



        }
        async Task ConnectUser(int id)
        {
            var user = await _dataContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            ClientUser.Add(Context.ConnectionId, user);
            var convteams= await _dataContext.ConvTeams.Where(x=>x.Users.Where(x=>x.Id==user.Id).Any()).ToListAsync();
            foreach (var convteam in convteams)
            {
                if (ClientConnection.ContainsKey(convteam.Id.ToString()))
                {
                    ClientConnection[convteam.Id.ToString()].Add(user);

                }
                else
                {
                    ClientConnection.Add(convteam.Id.ToString(), new List<User> { user });
                }
                await Groups.AddToGroupAsync(Context.ConnectionId, convteam.Id.ToString());
            }   
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var user = ClientUser[Context.ConnectionId];
            var convteams = await _dataContext.ConvTeams.Where(x => x.Users.Where(x => x.Id == user.Id).Any()).ToListAsync();
            foreach (var convteam in convteams)
            {
                ClientConnection[convteam.Id.ToString()].Remove(user);
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, convteam.Id.ToString());
            }
            ClientUser.Remove(Context.ConnectionId);
        }
        
    }
}
