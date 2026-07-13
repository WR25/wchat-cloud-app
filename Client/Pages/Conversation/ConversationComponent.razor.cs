using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;
using System.Security.Claims;
using WhatsappCloudApp.Client.Service.AuthService;
using WhatsappCloudApp.Client.Service.SignalRService;

namespace WhatsappCloudApp.Client.Pages.Conversation
{
    public partial class ConversationComponent
    {
        
        string username = string.Empty;
        string idUser= string.Empty;
        string roleuser= string.Empty;
        public async Task getInfofromAuth()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            if (user.Identity.IsAuthenticated)
            {
                var emailClaim = user.FindFirst(ClaimTypes.Email);
                if (emailClaim != null)
                {
                    var email = emailClaim.Value;
                }
                var nameClaim = user.FindFirst(ClaimTypes.Name);
                if (nameClaim != null)
                {
                    username = nameClaim.Value;

                }
                var roleClaim = user.FindFirst(ClaimTypes.Role);
                if (nameClaim != null)
                {
                    roleuser = roleClaim.Value;
                }
                var claim = user.FindFirst("id");
                if (claim != null)
                {
                    idUser = claim.Value;
                }
            }
            else
            {
                // User is not authenticated, handle it accordingly
            }
        }


        private string DetermineIcon(string mimeType)
        {


            switch (mimeType)
            {
                case "text/plain":
                    return "fas fa-file-alt"; // Assuming Font Awesome icon for text file

                case "application/pdf":
                    return "fas fa-file-pdf";

                case "application/vnd.ms-powerpoint":
                case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                    return "fas fa-file-powerpoint";

                case "application/msword":
                case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                    return "fas fa-file-word";

                case "application/vnd.ms-excel":
                case "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet":
                    return "fas fa-file-excel";

                // Add more cases for other MIME types
                default:
                    return "fas fa-file";

            }
        }

        //map
        int zoom = 3;
        bool showMadridMarker;
        
        RadzenGoogleMap map;

        void OnMapClick(GoogleMapClickEventArgs args)
        {
            Console.WriteLine($"Map clicked at Lat: {args.Position.Lat}, Lng: {args.Position.Lng}");
        }

        async Task OnMarkerClick(RadzenGoogleMapMarker marker)
        {
            var message = $"Custom information about <b>{marker.Title}</b>";

            var code= $@"
var map = Radzen['{map.UniqueID}'].instance;
var marker = map.markers.find(m => m.title == '{marker.Title}');
if(window.infoWindow) {{window.infoWindow.close();}}
window.infoWindow = new google.maps.InfoWindow({{content: '{message}'}});
setTimeout(() => window.infoWindow.open(map, marker), 200);
";

            await JSRuntime.InvokeVoidAsync("eval", code);
        }



        //hub
        
        
        

       static public HubConnection? hubConnection;

       
         List<string> users = new List<string>();


        private async Task Connect()
        {
            hubConnection = new HubConnectionBuilder().WithUrl(_nav.ToAbsoluteUri("/teamchathub?username=" + username + "&conv=" + conversation.Id.ToString())).Build();
            hubConnection.On<string, Message>("ReiveMessagegg", (user, message) =>
            {
                Console.WriteLine(message.Id);
                if (conversation.To == message.From)
                {
                    if (!conversation.Messages.Exists(x => x.Id == message.Id))

                        conversation.Messages.Insert(0, message);

                }

                StateHasChanged();
            });
            hubConnection.On<string, Message>("resive", (user, message) =>
            {
                Console.WriteLine(message.Id);
                if (conversation.To == message.To)
                {
                    if (!conversation.Messages.Exists(x => x.Id == message.Id))

                        conversation.Messages.Insert(0, message);

                }

                StateHasChanged();
            });
            hubConnection.On<string, Message>("resivemedia", (user, message) =>
            {

                if (conversation.To == message.To)
                {
                    if (!conversation.Messages.Exists(x => x.Id == message.Id))

                        conversation.Messages.Insert(0, message);

                }

                StateHasChanged();
            });


            

            await hubConnection.StartAsync();
        }


        private async Task send()
        {
            //if (hubConnection != null)
            //{
            //    await hubConnection.SendAsync("SendMessage", conversation.To, ms);
            //    message = string.Empty;
            //}
            //if (hubConnectionUsers != null)
            //{
            //    await hubConnectionUsers.SendAsync("SendMessageToTeam", ms);
            //    message = string.Empty;
            //}
            await _signalRService.SendMessageToGroupAsync(ms);
        }
        private async Task sendMedia(MediaResponeForWtp mediaResponeForWtp)
        {
            if (hubConnection != null)
            {
                await hubConnection.SendAsync("SendMedia", mediaResponeForWtp);

            }
            if (hubConnectionUsers != null)
            {
                await hubConnectionUsers.SendAsync("SendMedia", mediaResponeForWtp);

            }
            await _signalRService.SendMediaToGroupAsync(mediaResponeForWtp);

        }


        public bool isconnected => hubConnection?.State == HubConnectionState.Connected;

        public async ValueTask DisposeAsync()
        {
            if (hubConnection != null)
            {
                await hubConnection.DisposeAsync();
            }
            if (hubConnectionUsers != null)
            {
                await hubConnectionUsers.DisposeAsync();
            }
            _signalRService.MessageReceived -= HandleMessageReceived;
            _signalRService.ListUsers -= UpdateUsersList;
            await _signalRService.LeaveGroupConversationAsync();
        }



        //hub users
        static public HubConnection? hubConnectionUsers;
        private async Task ConnectUsers()
        {
            hubConnectionUsers = new HubConnectionBuilder().WithUrl(_nav.ToAbsoluteUri("/Group?username=" + username )).Build();
            hubConnectionUsers.On<Message>("resive", (mes) =>
            {
                if(!conversation.Messages.Where(x=>x.Id==mes.Id).Any() )
                    conversation.Messages.Insert(0, mes);
                StateHasChanged();
                
            });
            hubConnectionUsers.On<List<string>>("ListUser", async (users) =>
            {
               if (users != this.users)
               {
                    this.users.Clear();
                    this.users = users;
                    
               }
                StateHasChanged();
            }
                
            );
            hubConnectionUsers.On<Message>("update", (mes) =>
            {
                var message = conversation.Messages.Where(x => x.Id == mes.Id).FirstOrDefault();
                if (message != null)
                {
                    message.IsRead = true;
                }
                StateHasChanged();
            });
            
            await hubConnectionUsers.StartAsync();
            await hubConnectionUsers.SendAsync("JoinTeam", conversation.Id.ToString());
        }
        

        //block
        string ExcuseMessage;
        public async Task BlockNumber()
        {

            var block = new BlockDTO
            {
                PhoneNumber = conversation.from,
                UserId = int.Parse(await _authService.GetId()),
                Excuse = ExcuseMessage
            };
           await _phoneservice.BlockPhone(block);
            DialogService.Close();
        }



       










    }
}
