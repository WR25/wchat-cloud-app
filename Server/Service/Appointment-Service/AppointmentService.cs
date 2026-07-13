using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.JWT;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Appointment_Service
{
    public class AppointmentService : IAppointmentService
    {
        private readonly DataContext _dataContext;
        private readonly ReadCookies _readCookies;

        public AppointmentService(DataContext dataContext,ReadCookies readCookies)
        {
            _dataContext = dataContext;
            _readCookies = readCookies;
        }
        public async Task<Appointment> AddAppointment(Appointment appointment)
        {
            if(appointment == null || appointment.UserId==0)
            {
                return null;
            }
            await _dataContext.Appointments.AddAsync(appointment);
            await _dataContext.SaveChangesAsync();
            return appointment;
        }

        public async Task<List<Appointment>> DeleteAppointment(int id)
        {
            
            try
            {
                var result = await _dataContext.Appointments.FirstOrDefaultAsync(x => x.Id == id);
                _dataContext.Appointments.Remove(result);
                await _dataContext.SaveChangesAsync();
                return await GetAppointments();
            }catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<Appointment> GetAppointment(int id)
        {
            var result = await _dataContext.Appointments.FirstOrDefaultAsync(x => x.Id == id);
            return result;
        }

        public async Task<List<Appointment>> GetAppointments()
        {
            var role = _readCookies.GetRoleFromToken();
            var id = _readCookies.GetIdFromToken();
            if (role == "isAdmin")
                return await  _dataContext.Appointments.ToListAsync();
            return await _dataContext.Appointments.Where(x => x.UserId == int.Parse(id)).ToListAsync();
        }

        public async Task<List<Appointment>> GetAppointmentsByIdUser(int id)
        {
            
            return await _dataContext.Appointments.Where(x => x.UserId == id).ToListAsync();
        }

        public async Task<Appointment> UpdateAppointment(Appointment appointment)
        {
            _dataContext.Appointments.Update(appointment);
            await _dataContext.SaveChangesAsync();
            return appointment;
        }
    }
}
