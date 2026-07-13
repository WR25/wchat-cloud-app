
using Radzen;
using System.Net;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;

namespace WhatsappCloudApp.Client.Service.CHatBotService
{
    public class ChatBotService : ICHatBotService
    {
        private readonly IAuthService _authService;
        private readonly NotificationService notificationService;

        public ChatBotService(IAuthService authService,NotificationService notificationService)
        {
            _authService = authService;
            this.notificationService = notificationService;
        }
       

        public async Task<ChatBot> AddChatBotAsync(ChatBot chatBot)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.PostAsJsonAsync("/api/ChatBot", chatBot);
            
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                notificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not authorized to perform this action");
            }
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine(error);
                notificationService.Notify(NotificationSeverity.Error, "Bad Request", error);
            }
            return await response.Content.ReadFromJsonAsync<ChatBot>();
        }

        public async Task DeleteChatBotAsync(int id)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.DeleteAsync($"/api/ChatBot/{id}");
            
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                notificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not authorized to perform this action");
            }
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                notificationService.Notify(NotificationSeverity.Error, "Bad Request", "The request is invalid");
            }
        }

        public async Task<ChatBot> GetChatBotAsync(int id)
        {
            try
            {
                var http = await _authService.GetHttpClient();
                var response = await http.GetAsync($"/api/ChatBot/{id}");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    notificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not authorized to perform this action");
                }
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    notificationService.Notify(NotificationSeverity.Error, "Bad Request", "The request is invalid");
                }
                return await response.Content.ReadFromJsonAsync<ChatBot>();
            }catch (Exception e)
            {
               
                return null;
            }
        }

        public async Task<ChatBot> UpdateChatBotAsync(ChatBot chatBot)
        {
            var http = await _authService.GetHttpClient();
            var response =await  http.PutAsJsonAsync("/api/ChatBot", chatBot);
            
            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                notificationService.Notify(NotificationSeverity.Error, "Unauthorized", "You are not authorized to perform this action");
            }
            if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                notificationService.Notify(NotificationSeverity.Error, "Bad Request", "The request is invalid");
            }
            return await response.Content.ReadFromJsonAsync<ChatBot>();
        }
    }
}
