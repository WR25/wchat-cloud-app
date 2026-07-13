using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public string Text { get; set; }= string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Statue { get; set; } = "NotStarted";
        public int UserId { get; set; } = 0;
        public int For { get; set; } = 0;
    }
}
