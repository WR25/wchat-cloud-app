

using Microsoft.AspNetCore.Components;
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;
using static System.Net.WebRequestMethods;

namespace WhatsappCloudApp.Client.Service.TeamService
{
    public class TeamService : ITeamService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService authService;
        private readonly NotificationService _notificationService;
        private readonly NavigationManager _navigationManager;

        public TeamService(HttpClient httpClient, IAuthService authService, NotificationService notificationService,NavigationManager navigationManager)
        {
            this.authService = authService;
            _notificationService = notificationService;
            _navigationManager = navigationManager;
            _httpClient = httpClient;
        }

        public List<Team> Teams { get; set; } = new List<Team>();

        public async Task AddTeam(TeamDTO team)
        {
            var http = await authService.GetHttpClient();

            var result = await http.PostAsJsonAsync("/api/Team", team);
            if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
            }
            else if (result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                var errorContent = await result.Content.ReadAsStringAsync();
                Console.WriteLine(errorContent);
                _notificationService.Notify(NotificationSeverity.Error, "Error", $"Error: {result.StatusCode}, Content: {errorContent}");
            }
            else
            {
                await GetTeamsAsync();
            }
        }

        public async Task DeleteTeamAsync(int id)
        {
            var http = await authService.GetHttpClient();

            var result = await http.DeleteAsync("/api/Team/" + id);
            if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
            }
            if (result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", result.RequestMessage.ToString());
            }
            GetTeamsAsync();
        }

        public async Task<Team> GetTeamByIdAsync(int id)
        {
            try
            {
                var http = await authService.GetHttpClient();

                var result = await http.GetAsync("/api/Team/" + id);
                if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await authService.LogOut();
                }
                else if (result.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _notificationService.Notify(NotificationSeverity.Error, "Error", "Team not found");
                    _navigationManager.NavigateTo("/");
                }
                else if (result.StatusCode != System.Net.HttpStatusCode.OK)
                {
                    _notificationService.Notify(NotificationSeverity.Error, "Error", result.RequestMessage.ToString());
                }
                else
                {
                    return await result.Content.ReadFromJsonAsync<Team>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                _notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message);
            }
            return null;
        }

        

        public async Task GetTeamsAsync()
        {
            var http = await authService.GetHttpClient();

            var response = await http.GetAsync("/api/Team");
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
            }
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
                await authService.LogOut();
            }
            Teams = await response.Content.ReadFromJsonAsync<List<Team>>();
        }

        public async Task<List<Team>> GetTeamsUserInAsync()
        {
            var http = await authService.GetHttpClient();

            var response = await http.GetAsync("/api/Team/user");
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
               
                await authService.LogOut();
            }
            if (response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                return await response.Content.ReadFromJsonAsync<List<Team>>();
            }
            return null;
        }

        public async Task UpdateTeam(Team team)
        {
            var http = await authService.GetHttpClient();

            var value = new TeamDTO {
                Id = team.Id,
                IDwhatsapp = team.IDwhatsapp,
                Name = team.Name,
                IdFolderDrive = team.IdFolderDrive,
                PhoneNumber = team.PhoneNumber,
                Description = team.Description,
                ProjectManagerID=team.ProjectManager.Id,
                
            };
            value.UserID = team.Users.Select(x => x.Id).ToList();
            var result = await http.PutAsJsonAsync("/api/Team", value);
            if (result.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
            }
            if (result.StatusCode != System.Net.HttpStatusCode.OK)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", result.RequestMessage.ToString());
            }
            GetTeamsAsync();
        }
    }
}
