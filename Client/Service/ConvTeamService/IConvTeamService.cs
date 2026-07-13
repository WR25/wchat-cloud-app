namespace WhatsappCloudApp.Client.Service.ConvTeamService
{
    public interface IConvTeamService
    {
        Task<List<ConvTeam>> GetTeamConvList();
        Task<List<ConvTeam>> AddConvTeamList(ConvTeam convTeam);

    }
}
