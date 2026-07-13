
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;

namespace WhatsappCloudApp.Client.Service.ConvTeamService
{
    public class ConvTeamService : IConvTeamService
    {
        private readonly IAuthService _authService;
        private readonly NotificationService _notificationService;

        public ConvTeamService(IAuthService authService, NotificationService notificationService)
        {
            _authService = authService;
            _notificationService = notificationService;
        }
        public Task<List<ConvTeam>> AddConvTeamList(ConvTeam convTeam)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ConvTeam>> GetTeamConvList()
        {
            var http=await _authService.GetHttpClient();
            var response = await http.GetAsync("/api/ConvTeam");
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
            }
            if(response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
            }
            return await response.Content.ReadFromJsonAsync<List<ConvTeam>>();

        }
    }
}
