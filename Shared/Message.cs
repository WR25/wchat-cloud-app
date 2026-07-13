using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class Message
    {
        public int Id { get; set; }
        public string To { get; set; } = string.Empty;
        public string From { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        //TextMessageContext
        public string FromContext { get; set; } = string.Empty;
        public string IdContext { get; set; } = string.Empty;

        //Image / Audio / sticker / document
        public string Caption { get; set; } = string.Empty;
        public string MimeType { get; set; } = string.Empty;
        public string Sha256 { get; set; } = string.Empty;
        public string IdMedia { get; set; } = string.Empty;
        public string Filename { get; set; } = string.Empty;

        public byte[]? data { get; set; } 
        public string base64 { get; set; } = string.Empty;
        public int UserID { get; set; } = 0;
        public int fileid { get; set; } = 0;
        public bool IsRead { get; set; }=false;

        //formessage





    }
}
