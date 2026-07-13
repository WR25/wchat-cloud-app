using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class QRMessage
    {
        public int Id { get; set; }
        public string WhatsappId { get; set; } = string.Empty;
        public string Message { get; set; }=string.Empty;
        public string Code { get; set; }=string.Empty;
        public string ProfiledMessage { get; set; } = string.Empty;
        public string DeeplinkUrl { get; set; } = string.Empty;
        public string QrImmageUrl { get; set; } = string.Empty;
        public int FileId { get; set; } = 0;
    }
}
