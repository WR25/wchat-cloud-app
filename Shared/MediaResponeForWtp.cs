using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class MediaResponeForWtp
    {
        public string mediaid { get; set; } = string.Empty;
        public string mediatype { get; set; } = string.Empty;
        public string filename { get; set; } = string.Empty;
        public string from { get; set; } = string.Empty;
        public string to { get; set; } = string.Empty;
        public string Caption { get; set; } = string.Empty;
        public int fileid { get; set; } = 0;
        public int UserId { get; set; } = 0;
    }
}
