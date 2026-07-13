using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class TeamDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string IDwhatsapp { get; set; } = null;
        public string IdFolderDrive { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int ProjectManagerID { get; set; } = 0;
        public List<int> UserID { get; set; } = null;
    }
}

