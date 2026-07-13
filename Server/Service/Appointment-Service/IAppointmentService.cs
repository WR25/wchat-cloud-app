using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Appointment_Service
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAppointments();
        Task<List<Appointment>> GetAppointmentsByIdUser(int id);
        Task<Appointment> GetAppointment(int id);
        Task<Appointment> AddAppointment(Appointment appointment);
        Task<Appointment> UpdateAppointment(Appointment appointment);
        Task<List<Appointment>> DeleteAppointment(int id);
    }
}
