using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Service.User_Service
{
    public interface IUserService
    {
        Task<List<User>> GetUsers();
        Task<User> GetUser(int id);
        Task<List<User>> DeletUser(int id);
        Task<List<User>> UpdatUser(User user);
        Task<List<User>> AddUser(User user);
        Task<User> RegisterUser(User user);
        Task<User> LoginUser(string email, string password);
        Task<bool> findemail(string email);
        Task<User>GetProfile(int id);
        Task<User> UpdateProfile(User user);
    }
}
