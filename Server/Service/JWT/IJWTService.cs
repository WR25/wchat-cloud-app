using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Service.JWT
{
    public interface IJWTService
    {
        string CreatToken(User user);
        string ReadJWT(string jwt);
        string CreatTokenadmin(User user);
        bool ReadJWTadmin(string jwt);
    }
}
