
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;

namespace WhatsappCloudApp.Client.Service.ProfileService
{
    public class ProfileService : IProfileService
    {
        private readonly IAuthService _authService;
        private readonly NotificationService _notificationService;

        public ProfileService(IAuthService authService,NotificationService notificationService)
        {
            _authService = authService;
            _notificationService = notificationService;
        }
        public async Task<User> GetProfile(int id)
        {
            var http= await _authService.GetHttpClient();
            var response = await http.GetAsync($"api/Profile");
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<User>();
                
                return result;
            }
            else
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", "Failed to get profile");
                return null;
            }
        }

        public async Task<User> UpdateProfile(User user)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.PutAsJsonAsync("api/Profile", user);
            if (response.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Success, "Success", "Profile updated successfully");
                return user;
            }
            else
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", "Failed to update profile");
                return null;
            }   
        }
    }
}
