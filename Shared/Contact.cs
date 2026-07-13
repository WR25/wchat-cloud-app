using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class Contact
    {
        public int Id { get; set; }
        public string IdProject { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; }=string.Empty;
        public List<Phone> Phones { get; set; } = new List<Phone>();
        public List<Team> Teams { get; set; } = new List<Team>();
        public string IdFolderDrive { get; set; } = string.Empty;
    }
}
