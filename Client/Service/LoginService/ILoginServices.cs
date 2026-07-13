namespace WhatsappCloudApp.Client.Service.LoginService
{
    public interface ILoginServices
    {
        Task<string> FindEmail(string email);
        Task<User> RegisterUser(User user);
        Task<string> LoginUser(UserDTO userDTO);
        Task<string> SendCodeVerification(string code);
    }
}
