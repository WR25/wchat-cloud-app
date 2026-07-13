using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.ConvTeams_Service
{
    public interface IConvTeamService
    {
        Task<ConvTeam> CreateConvTeam(ConvTeam convTeam);
    }
}
