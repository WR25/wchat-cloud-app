using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class MyEntityWithFile
    {
        public int Id { get; set; }
        public byte[] File { get; set; }=new byte[0];
        public string filename { get; set; } = string.Empty;
        public string filePath { get; set; }=string.Empty;
        public string ContentType { get; set; } = string.Empty;
    }
}
