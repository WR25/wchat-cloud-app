
using Microsoft.AspNetCore.Components;
using System.Linq.Expressions;
using System.Text.Json;
using System.Net.Http.Json;
using System.Net;
using WhatsappCloudApp.Client.Service.AuthService;
using Radzen;


namespace WhatsappCloudApp.Client.Service.UserService
{
    public class UserService : IUserService
    {
        private readonly HttpClient _httpClient;
        private readonly NavigationManager _navigation;
        private readonly IAuthService authService;
        private readonly NotificationService _notificationService;

        public List<User> Users { get; set; }=new List<User>();
        public UserService( HttpClient httpClient,NavigationManager navigation,IAuthService authService, NotificationService notificationService)
        {
            _httpClient = httpClient;
            _navigation = navigation;
            this.authService = authService;
            _notificationService = notificationService;
        }

        public async Task addUser(User user)
        {
            var respone=await _httpClient.PostAsJsonAsync("/api/User/register",user);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            //if (respone.StatusCode == HttpStatusCode.OK)
            //    _navigation.NavigateTo("/IndexAdmin");
            else
                 _notificationService.Notify(NotificationSeverity.Success, "Added",  respone.RequestMessage.ToString());
        }

        public async Task GetUsers()
        {
            var respone = await _httpClient.GetAsync("/api/User");
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            Users = await respone.Content.ReadFromJsonAsync<List<User>>();
        }

        public async Task<User?> GetUser(int Id)
        {
            var respone = await _httpClient.GetAsync("/api/User/" + Id);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
                return null;
            }
            else
                await GetUsers();
                return await respone.Content.ReadFromJsonAsync<User>();
        }

        public async Task removeUser(User user)
        {
            int id = user.Id;
            var response = await _httpClient.DeleteAsync($"api/User/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
               
            }

            if (response.IsSuccessStatusCode)
            {
                // Optionally refresh the user list or perform any necessary actions
                await GetUsers();
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                // Handle the case where the user is not found
                // You may choose to display a message or handle it as needed
            }
            else
            {
                var errorMessage = await response.Content.ReadAsStringAsync();
                _notificationService.Notify(NotificationSeverity.Error, "Error", errorMessage);
                
            }
        }


        public async Task updateUser(User user)
        {
            
            if (user.Password != Users.Where(x => x.Id == user.Id).FirstOrDefault().Password)
            {
                user.Password=BCrypt.Net.BCrypt.HashPassword(user.Password);
            }
            

            var respone = await _httpClient.PutAsJsonAsync("/api/User", user);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
                var errorMessage = await respone.Content.ReadAsStringAsync();
                _notificationService.Notify(NotificationSeverity.Error, "Error", errorMessage);
                
            }
        }
        
    }
}
