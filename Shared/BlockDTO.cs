using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class BlockDTO
    {

        public string PhoneNumber { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string Excuse { get; set; }= string.Empty;
        public int ContactId { get; set; } = 0;
    }
}
