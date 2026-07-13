using WhatsappCloudApp.Client.Pages.User_Components;

namespace WhatsappCloudApp.Client.Service.AuthService
{
    
    public interface IAuthService
    {
        
        Task LogOut();
        Task<string> GetId();
        Task<string> GetUserName();
        Task<string> GetEmail();
        Task<string> GetRole();
        Task<string> getToken();
        Task<HttpClient> GetHttpClient();
    }
}
