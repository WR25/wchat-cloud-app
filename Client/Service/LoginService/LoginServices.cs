using System.Net.Http.Json;
using System.Net;
using WhatsappCloudApp.Client.Pages.User_Components;
using Microsoft.AspNetCore.Components;
using WhatsappCloudApp.Client.Service.AuthService;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using Radzen;

namespace WhatsappCloudApp.Client.Service.LoginService
{
    public class LoginServices : ILoginServices
    {
        private readonly HttpClient _httpClient;
        private readonly NavigationManager _nav;
        private readonly IAuthService authService;
        private readonly NotificationService _notificationService;

        public LoginServices(HttpClient httpClient,NavigationManager nav,IAuthService authService,NotificationService notificationService)
        {
            
            _nav = nav;
            this.authService = authService;
            _notificationService = notificationService;
            _httpClient = httpClient;
            //this._httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", authService.getToken().Result);
        }

        public async Task<string> FindEmail(string email)
        {
            var response = await _httpClient.GetAsync($"api/User/findemail?email={email}");
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                return result;
            }
            else
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
                return null;
            }
        }

        public async Task<User> RegisterUser(User user)
        {
            var http = await authService.GetHttpClient();
            var response = await http.PostAsJsonAsync("api/User/register", user);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                _notificationService.Notify(NotificationSeverity.Success, "Success", "User registered successfully");
                return null;
            }
            else
            {
                if(response.StatusCode == HttpStatusCode.Unauthorized) 
                {
                    LogOut logOut = new LogOut();
                    await logOut.Logout();
                    _nav.NavigateTo("/");

                }
                else
                {
                    _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
                }
                return null;
            }
        }

        public async Task<string> LoginUser(UserDTO userDTO)
        {

            var response = await _httpClient.PostAsJsonAsync("api/User/Login", userDTO);
            if (response.StatusCode==HttpStatusCode.OK)
            {
                
                return await response.Content.ReadAsStringAsync();
               
            }else if (response.StatusCode == HttpStatusCode.Accepted)
            {
                
                return "need verification code";
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", "User not found.");
                return null;
            }
            else if (response.StatusCode == HttpStatusCode.BadRequest)
            {
                 _notificationService.Notify(NotificationSeverity.Error, "Error", "Invalid email or password.");
                return null;
            }
            else
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
                return null;
            }

        }

        public async Task<string> SendCodeVerification(string code)
        {

            var c = new VerificationCode { Code = code };
            var response = await _httpClient.PostAsJsonAsync("api/User/verify", c);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }
            else
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
                return null;
            }
        }
    }
}
