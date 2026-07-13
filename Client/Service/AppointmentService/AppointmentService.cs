
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;

namespace WhatsappCloudApp.Client.Service.AppointmentService
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAuthService _authService;
        private readonly NotificationService _notificationService;

        public AppointmentService(IAuthService authService,NotificationService notificationService)
        {
            _authService = authService;
            _notificationService = notificationService;
        }
        public List<Appointment> Appointments { get ; set ; } = new List<Appointment>();

        public async Task AddAppointment(Appointment appointment)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.PostAsJsonAsync("api/Appointment", appointment);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();

            }
            if (!response.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());

            }
            var result = await response.Content.ReadFromJsonAsync<Appointment>();

            //await GetConversations(message.To);   

            Appointments.Add( result);
        }

        public async Task DeleteAppointment(int id)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.DeleteAsync("api/Appointment/" + id);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();

            }
            if (!response.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());

            }
            Appointments.Remove(Appointments.FirstOrDefault(x => x.Id == id));
        }

        public Task GetAppointment(int id)
        {
            throw new NotImplementedException();
        }

        public async Task GetAppointments()
        {
           var http = await _authService.GetHttpClient();
            var response = await http.GetAsync("api/Appointment");
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                _authService.LogOut().Wait();

            }
            if (response.Content.Headers.ContentType.MediaType == "application/json")
            {
                var result = await response.Content.ReadAsStringAsync();
                Appointments =  response.Content.ReadFromJsonAsync<List<Appointment>>().Result;
            }
            
        }

        public async Task GetAppointmentsByIdUser(int id)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.GetAsync("api/Appointment/" + id);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();

            }
            
                var result = await response.Content.ReadAsStringAsync();
                Appointments = await response.Content.ReadFromJsonAsync<List<Appointment>>();
            
        }

        public async Task UpdateAppointment(Appointment appointment)
        {
            var http = await _authService.GetHttpClient();
            var response = await http.PutAsJsonAsync("api/Appointment", appointment);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await _authService.LogOut();

            }
            if (!response.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());

            }
            var result = await response.Content.ReadFromJsonAsync<Appointment>();
            var index = Appointments.FindIndex(x => x.Id == result.Id);
            Appointments[index] = result;
        }
    }
}
