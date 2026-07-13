namespace WhatsappCloudApp.Client.Service.TeamService
{
    public interface ITeamService
    {
        public List<Team> Teams { get; set; }
        Task GetTeamsAsync();
        Task<List<Team>> GetTeamsUserInAsync();
        Task<Team> GetTeamByIdAsync(int id);
        Task UpdateTeam(Team team);
        Task DeleteTeamAsync(int id);
        Task AddTeam(TeamDTO team);
        
    }
}
