using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class TemplateMessage
    {
        public int Id { get; set; }
        public string Title { get; set; }=string.Empty;
        public string Tag { get; set; }=string.Empty;
        public Message Message { get; set; } = new Message();
    }
}
