
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;

namespace WhatsappCloudApp.Client.Service.PhoneService
{
    public class PhoneService : IPhoneService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService authService;
        private readonly NotificationService _notificationService;

        public PhoneService(HttpClient httpClient,IAuthService authService,NotificationService notificationService)
        {
            
            this.authService = authService;
            _notificationService = notificationService;
            _httpClient = httpClient;
            
        }
        public List<Phone> Phones { get; set; }= new List<Phone>();

        public async Task addPhonesAsync(Phone phone)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync<Phone>("/api/Phone", phone);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
               _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());

            }
            Phones=await respone.Content.ReadFromJsonAsync<List<Phone>>();
        }

        public async Task<List<Phone>> AddRangePhone(List<Phone> phoneList)
        {

            var http = await authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync("/api/Phone/Addrange", phoneList);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
            }
            GetPhonesAsync();
            return await respone.Content.ReadFromJsonAsync<List<Phone>>();
        }

        public async Task<bool> BlockPhone(BlockDTO block)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync<BlockDTO>("/api/Phone/Block", block);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode) 
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());

            return true;

        }

        public async Task DeletePhoneAsync(Phone phone)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.DeleteAsync("/api/Phone/"+phone.Id);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
            }
            GetPhonesAsync();
        }

        public async Task GetPhonesAsync()
        {
            var http = await authService.GetHttpClient();
            var respone = await http.GetAsync("/api/Phone");
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
            Phones = await respone.Content.ReadFromJsonAsync<List<Phone>>();
        }

        public async Task UpdatePhone(Phone phone)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PutAsJsonAsync("/api/Phone", phone);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode) {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
            }
            Phones = await respone.Content.ReadFromJsonAsync<List<Phone>>();
        }
    }
}
