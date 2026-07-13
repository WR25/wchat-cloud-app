
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.VisualBasic;
using Radzen;
using WhatsappCloudApp.Client.Service.AuthService;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Client.Service.SignalRService
{
    public class SignalRService : ISignalRService
    {
        static private HubConnection _connection;
        static private HubConnection _connectionConversation;
        private readonly NavigationManager navigation;
        private readonly NotificationService _notificationService;
        private readonly IAuthService authService;
        private bool isSubscribedToMessageReceived = false;


        public List<Message> Messages { get ; set ; }= new List<Message>();
        

        Message ms = new Message();

        public event Action<Message> MessageReceived;
        public event Action<List<string>> ListUsers;

        //public event Action<string> OnMessageReceived { get;set; }

        public SignalRService(NavigationManager navigation,NotificationService notificationService,IAuthService authService)
        {
            this.navigation = navigation;
            _notificationService = notificationService;
            this.authService = authService;
        }
        public async Task ConnectAsync()
        {
            string id = await authService.GetId();
           
            string hubUrl = "/Notification?user=" + id;
            try
            {
                _connection = new HubConnectionBuilder()
                    .WithUrl(navigation.ToAbsoluteUri(hubUrl))
                    .Build();

                _connection.Closed += async (error) =>
                {
                    // Retry connection after delay
                    await Task.Delay(5000);
                    await _connection.StartAsync();
                };

                _connection.On<Message>("Notification", (message) =>
                {
                    ms = message;
                    _notificationService.Notify(new NotificationMessage
                    {
                        Severity = NotificationSeverity.Info,
                        Summary = " Nouveau message",
                        Detail = $"{message.From}: {message.Body}",
                        Duration = 4000,
                        Click = navigatetomessages,
                    }); ;
                });
               

                await _connection.StartAsync();
            }
            catch (HttpRequestException)
            {
                // Retry connection after delay
                await Task.Delay(5000);
                
            }
        }

        private void navigatetomessages(NotificationMessage message)
        {
            navigation.NavigateTo($"/List/{ms.To}");
        }

        public async Task JoinGroupAsync(string groupName)
        {
            await _connectionConversation.SendAsync("JoinTeam", groupName);
        }

        public async Task LeaveGroupAsync()
        {
          await _connection.DisposeAsync();
        }
        public async Task LeaveGroupConversationAsync()
        {
            if (_connectionConversation != null)
            {
                _connectionConversation.Remove("resive");
                _connectionConversation.Remove("ListUser");
                _connectionConversation.Remove("update");
                await _connectionConversation.SendAsync("Leaveteamgroup");
                await _connectionConversation.DisposeAsync();
                _connectionConversation = null; // Clear the reference to avoid reuse
                isSubscribedToMessageReceived = false;// Ensure the reference is cleared to avoid reuse
            }
        }

        public async Task SendMessageToGroupAsync( Message message)
        {
            await _connectionConversation.SendAsync("SendMessageToTeam", message);
           
        }

        //fix this code

        public async Task SendMediaToGroupAsync( MediaResponeForWtp message)
        {
            await _connectionConversation.SendAsync("SendMedia", message);
        }

        public async Task ConnectAsyncConversation()
        {
            string id = await authService.GetUserName();

            string hubUrl = "/Group?username=" + id;
            try
            {
                if(_connectionConversation != null)
                    await LeaveGroupConversationAsync();
                
                    _connectionConversation = new HubConnectionBuilder()
                    .WithUrl(navigation.ToAbsoluteUri(hubUrl))
                    .Build();

                    _connectionConversation.Closed += async (error) =>
                    {
                        // Retry connection after delay
                        await Task.Delay(5000);
                        await _connectionConversation.StartAsync();
                    };
                    if(!isSubscribedToMessageReceived)
                    {
                        _connectionConversation.On<Message>("resive", (message) =>
                        {
                            MessageReceived?.Invoke(message); // Raise the event instead of directly adding to the list
                        });

                        _connectionConversation.On<List<string>>("ListUser", async (users) =>
                        {
                            ListUsers?.Invoke(users);
                            Console.WriteLine(users.Count);

                        });
                        _connectionConversation.On<Message>("update", (mes) =>
                        {
                            var message = Messages.Where(x => x.Id == mes.Id).FirstOrDefault();
                            if (message != null)
                            {
                                message.IsRead = true;
                            }

                        });
                    await _connectionConversation.StartAsync();
                }
                
                
                
            }
            catch (HttpRequestException e)
            {
                // Retry connection after delay
                Console.WriteLine(e.Message);
                await Task.Delay(5000);

            }
        }
    }
}
