
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;

namespace WhatsappCloudApp.Client.Service.TemplateService
{
    public class TemplateService : ITemplateService
    {
        private readonly HttpClient _httpClient;
        private readonly NotificationService _notificationService;
        private readonly IAuthService _authService;

        public TemplateService(HttpClient httpClient, IAuthService _authService, NotificationService notificationService)
        {
            _httpClient = httpClient;
            _notificationService = notificationService;
            this._authService = _authService;
            _httpClient = httpClient;
            this._authService = _authService;
           
        }
        public List<TemplateMessage> TemplateMessages { get; set; }

        public async Task AddTemplate(TemplateMessage templateMessage)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.PostAsJsonAsync("/api/Message", templateMessage);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
            }
            else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {

                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
            }
            var result = await response.Content.ReadFromJsonAsync<TemplateMessage>();
            TemplateMessages.Add(result);
        }

        public async Task DeleteTemplate(int templateId)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.DeleteAsync("/api/Message/" + templateId);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
            }
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
            }
            var result = TemplateMessages.First(x => x.Id == templateId);
            TemplateMessages.Remove(result);
        }

        public async Task GetTemplateMessages()
        {
            var http = await _authService.GetHttpClient();
            var response = await http.GetAsync("/api/Message");
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
            }
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
            }
            var result = await response.Content.ReadFromJsonAsync<List<TemplateMessage>>();
            TemplateMessages = result;
        }

        public async Task<TemplateMessage> GetTemplateWhiteTag(string tag)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.GetAsync("/api/Message/" + tag);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
            }
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
            }
            return await response.Content.ReadFromJsonAsync<TemplateMessage>();
        }

        public async Task UpdateTemplate(TemplateMessage templateMessage)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.PutAsJsonAsync("/api/Message", templateMessage);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
            }
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
            }
            var result = await response.Content.ReadFromJsonAsync<TemplateMessage>();
            var existingTemplateMessage = TemplateMessages.First(x => x.Id == templateMessage.Id);
            if (existingTemplateMessage != null)
            {
                existingTemplateMessage = templateMessage;
            }
        }
    }
}
