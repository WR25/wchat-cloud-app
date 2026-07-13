namespace WhatsappCloudApp.Client.Service.AppointmentService
{
    public interface IAppointmentService
    {
        public List<Appointment> Appointments { get; set; }

        public Task GetAppointments();
        public Task GetAppointment(int id);
        public Task AddAppointment(Appointment appointment);
        public Task UpdateAppointment(Appointment appointment);
        public Task DeleteAppointment(int id);
        public Task GetAppointmentsByIdUser(int id);
    }
}
