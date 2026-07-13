using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class ConversationDTO
    {
        public int Id { get; set; }
        public string from { get; set; } = string.Empty;
        public int ContactId { get; set; }
        public string To { get; set; } = string.Empty;
        
        
    }
}
