using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class ConvTeam
    {
        public int Id { get; set; }
        public List<User> Users { get; set; }= new List<User>();
        public List<Message> Messages { get; set; } = new List<Message>();
        public string Name { get; set; }=string.Empty;
    }
}
