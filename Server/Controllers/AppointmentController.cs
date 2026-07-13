using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappCloudApp.Server.Service.Appointment_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }
        [HttpGet ]
        public async Task<ActionResult<List<Appointment>>> Get()
        {

            return Ok(await _appointmentService.GetAppointments());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Appointment>> Get(int id)
        {
            return Ok(await _appointmentService.GetAppointmentsByIdUser(id));
        }
        [HttpPost]
        public async Task<IActionResult> post(Appointment appointment)
        {
            var rsult = await _appointmentService.AddAppointment(appointment);
            if (rsult == null)
                return BadRequest("something wrong");
            return Ok(rsult);
        }
        [HttpPut]
        public async Task<IActionResult> Update(Appointment appointment)
        {
            var result = await _appointmentService.UpdateAppointment(appointment);
            if (result == null)
                return BadRequest("something wrong");
            return Ok(result);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> delete(int id)
        {
            var result = await _appointmentService.DeleteAppointment(id);
            if (result == null)
                return BadRequest("something wrong");
            return Ok(result);
        }
        
    }
}
