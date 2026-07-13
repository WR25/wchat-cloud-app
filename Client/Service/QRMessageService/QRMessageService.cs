
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Client.Service.QRMessageService
{
    public class QRMessageService : IQRMessageService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;
        private readonly NotificationService _notificationService;

        public List<QRMessage> qRMessages { get ; set ; }=new List<QRMessage>();
        public QRMessageService(HttpClient httpClient,IAuthService authService,NotificationService notificationService)
        {
            
            _authService = authService;
            _notificationService = notificationService;
            _httpClient = httpClient;
        }
        public async Task AddqRMessage(QRMessage qRMessage)
        {
            var http = await _authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync("/api/Message/QrMessage", qRMessage);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
                
            }
            if(!respone.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
            }
            var result = await respone.Content.ReadFromJsonAsync<QRMessage>();
            qRMessages.Add(result);
        }

        public async Task DelateQrMessage(int ind)
        {
            var http = await _authService.GetHttpClient();
            var respone = await http.DeleteAsync("/api/Message/delateQrMessage/" + ind);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
            }

            
            qRMessages.RemoveAt(ind);
        }

        public async Task GetQrMessages()
        {
            var http = await _authService.GetHttpClient();
            var respone = await http.GetAsync("/api/Message/ListQrMessageWhatsapp");
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
            }

            qRMessages = await respone.Content.ReadFromJsonAsync<List<QRMessage>>();
        }
    }
}
