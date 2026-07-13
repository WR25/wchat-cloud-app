using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.NewFolder
{
    public interface ITeamService
    {
        Task<List<Team>> GetTeams();
        Task<List<Team>> GetTeamsUserIn(int id);
        Task<Team> GetTeamById(int id);
        Task<List<Team>> UpdateTeam(TeamDTO team);
        Task<List<Team>> DeleteTeam(int id);
        Task<List<Team>> AddTeam(TeamDTO team);
        Task<string> GetTeamFolder(string whatsappid);
    }
}
