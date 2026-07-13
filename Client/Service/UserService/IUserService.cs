namespace WhatsappCloudApp.Client.Service.UserService
{
    public interface IUserService
    {
        public List<User> Users { get; set; }
        Task GetUsers();
        Task<User> GetUser(int Id);
        Task addUser(User user);
        Task removeUser(User user);
        Task updateUser(User user);
    }
}
