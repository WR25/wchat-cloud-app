using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class VoiceMessage
    {
        public string From { get; set; }
        public string To { get; set; }
        public string MimeType { get; set; }
        public byte[] datavoice { get; set; }
    }
}
