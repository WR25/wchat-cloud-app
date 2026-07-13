using Newtonsoft.Json;
using Radzen.Blazor;
using Radzen;
using Ctc = WhatsappCloudApp.Shared.Contact;
using Microsoft.AspNetCore.SignalR.Client;
using WhatsappCloudApp.Shared;
using Microsoft.VisualBasic;

namespace WhatsappCloudApp.Client.Pages.TeamComponent
{
	public partial class SendMessageUsingExcelComponent
	{
		
			RadzenUpload upload;
			List<Ctc> contacts = new List<Ctc>();

        void OnCompleteContact(UploadCompleteEventArgs args)
        {

            try
            {
                if (!args.Cancelled)
                {

                    var gg = args.RawResponse;


                    contacts = JsonConvert.DeserializeObject<List<Ctc>>(gg);

                    

                }
                else
                    completionMessage = "Upload Cancelled!";


            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);

            }
        }

        public HubConnection? HubConnection;
		string message;
		Message ms=new Message();
        private async Task Connect()
        {
			HubConnection=new HubConnectionBuilder().WithUrl(_nav.ToAbsoluteUri("/teamchathub?username=" + username + "&conv=")).Build();
            await HubConnection.StartAsync();
        }
        private async Task send()
        {
            if (HubConnection != null)
            {
				
                await HubConnection.SendAsync("SendMessage", conversationto, ms);
                
            }
        }


        public HubConnection? hubConnectionUsers;
        private async Task ConnectUsers()
        {
            hubConnectionUsers = new HubConnectionBuilder().WithUrl(_nav.ToAbsoluteUri("/Group?username=" )).Build();
            
           

            

            await hubConnectionUsers.StartAsync();
            await hubConnectionUsers.SendAsync("JoinTeam", conversationto);
        }

        async Task SendmessageTemplate()
        {
            
            await hubConnectionUsers.SendAsync("sendTemplateMessage", contacts, whatsappTemplateRecord,conversationto);
        }
        List<string> Codes = new List<string>
        {
             "ar", "en_US", "fr"
        };
    }
}
