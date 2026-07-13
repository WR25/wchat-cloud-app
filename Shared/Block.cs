using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class Block
    {
        public int Id { get; set; }
        public string PhoneNumber  { get; set; }=string.Empty;
        public User User { get; set; } 
        public string Excuse { get; set; }=string.Empty;
    }
}
