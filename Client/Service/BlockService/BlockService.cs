
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;

namespace WhatsappCloudApp.Client.Service.BlockService
{
    public class BlockService : IBlockService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService _authService;
        private readonly NotificationService _notificationService;

        public BlockService(HttpClient httpClient,IAuthService authService,NotificationService notificationService)
        {
            
            _authService = authService;
            _notificationService = notificationService;
            _httpClient = httpClient;
            
        }
        public List<Block> Blocks { get ; set ; }= new List<Block>();

        public async Task DeblcokNumber(string number)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.DeleteAsync("/api/Block/"+number);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
            }
            else if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
            }

        }

        public async Task GetListBlcok()
        {
            var http = await _authService.GetHttpClient();
            var response = await http.GetAsync("/api/Block");
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
                return;
            }
            else if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
                return;
            }
            Blocks = await response.Content.ReadFromJsonAsync<List<Block>>();
        }

        public async Task<bool> IsNumberBlocked(string number)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.GetAsync("/api/Block/"+number);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();
                return false;
            }
            else if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
                return false;
            }
            return await response.Content.ReadFromJsonAsync<bool>();
        }
    }
}
