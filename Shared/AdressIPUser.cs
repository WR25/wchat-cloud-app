using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class AdressIPUser
    {
        public int id { get; set; }
        public string ip { get; set; }=string.Empty;
        public string NameDevice { get; set; } = string.Empty;
        public string NameBrowser { get; set; } = string.Empty;
        public string NameOS { get; set; } = string.Empty;

        public string NameCountry { get; set; } = string.Empty;
        public string NameRegion { get; set; } = string.Empty;
        public string NameCity { get; set; } = string.Empty;
        public DateTime DateLogin { get; set; }=DateTime.Now;
        public DateTime LastTimeConnect { get; set; } = DateTime.Now;
    }
}
