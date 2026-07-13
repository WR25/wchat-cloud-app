namespace WhatsappCloudApp.Client.Service.ProfileService
{
    public interface IProfileService
    {
        Task<User> GetProfile(int id);
        Task<User> UpdateProfile(User user);
    }
}
