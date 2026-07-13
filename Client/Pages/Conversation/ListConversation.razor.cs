using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.VisualBasic;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Client.Pages.Conversation
{
    public partial class ListConversation
    {
        public HubConnection? hubConnection;

        string username = string.Empty;
        List<string> users = new List<string>();


        private async Task Connect()
        {
            hubConnection = new HubConnectionBuilder().WithUrl(_nav.ToAbsoluteUri("/teamchathub?username=" + username )).Build();
            hubConnection.On<string, Message>("ReiveMessagegg", (user, message) =>
            {
                var c= conversations.Where(x => (x.To == message.To && x.from == message.From) || (x.To == message.From && x.from == message.To)).First();
                Console.WriteLine(message.Id);
                if ( c !=null)
                {
                    if (!c.Messages.Exists(x => x.Id == message.Id)) { 

                        c.Messages.Insert(0, message);
                        conversations =conversations.OrderByDescending(x => x.Messages?.LastOrDefault()?.Id).ToList();
                    }
                }

                StateHasChanged();
            });
            hubConnection.On<string, Message>("resive", (user, message) =>
            {
                var c = conversations.Where(x => (x.To == message.To && x.from == message.From) || (x.To == message.From && x.from == message.To)).First();
                Console.WriteLine(message.Id);
                if (c != null)
                {
                    if (!c.Messages.Exists(x => x.Id == message.Id))

                        
                    conversations.Where(x=>x.Id==c.Id).First().Messages.Add(message);
                    conversations = conversations.OrderByDescending(x => x.Messages?.LastOrDefault()?.Id).ToList();
                }

                StateHasChanged();
            });
            hubConnection.On<string, Message>("resivemedia", (user, message) =>
            {
                var c = conversations.Where(x => (x.To == message.To && x.from == message.From) || (x.To == message.From && x.from == message.To)).First();
                Console.WriteLine(message.Id);
                if (c != null)
                {
                    if (!c.Messages.Exists(x => x.Id == message.Id)) { 

                        conversations.Where(x => x.Id == c.Id).First().Messages.Add(message);
                        conversations = conversations.OrderByDescending(x => x.Messages?.LastOrDefault()?.Id).ToList();
                    }
                }

                StateHasChanged();
            });


            


            await hubConnection.StartAsync();
        }


        static public HubConnection? hubConnectionUsers;
        private async Task ConnectUsers()
        {
            hubConnectionUsers = new HubConnectionBuilder().WithUrl(_nav.ToAbsoluteUri("/Group")).Build();
            hubConnectionUsers.On<Message>("resivelist", (mes) =>
            {
                //if((conversation.from==mes.From && conversation.To==mes.To)||(conversation.from==mes.To && conversation.To==mes.From)  )
                var c = conversations.Where(x => (x.To == mes.To && x.from == mes.From) || (x.To == mes.From && x.from == mes.To)).First();
                // Console.WriteLine(c.Id);
                if (!c.Messages.Where(x => x.Id == mes.Id).Any()) { 
                c.Messages.Insert(0, mes);
                conversations = conversations.OrderByDescending(x => x.Messages?.LastOrDefault()?.Id).ToList();
                }
                StateHasChanged();

            });
            await hubConnectionUsers.StartAsync();
            //await hubConnectionUsers.SendAsync("JoinTeam", IdWhatsapp);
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
        }

       
    }
}
