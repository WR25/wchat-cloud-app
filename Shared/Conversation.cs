using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class Conversation
    {
        public int Id { get; set; }
        public string from { get; set; } = string.Empty;
        public Contact Contact { get; set; }=new Contact();
        public string To { get; set; } = string.Empty;
        public List<Message> Messages { get; set; }= new List<Message>();

    }
}
