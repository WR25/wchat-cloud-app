using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class ContactDTO
    {
        public int Id { get; set; }
        public string IdProject { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<int> PhonesID { get; set; } = null;
        public List<int> Teamid { get; set; } = new List<int>();
    }
}
