using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class WhatsappTemplateRecord
    {
        public record FileUploadPayload
        {
            public string fileName { get; set; } = string.Empty;
            public string uploadType { get; set; } = string.Empty;
        }


        public enum enumMessageType
        {
            Audio,
            Doc,
            Image,
            Text,
            Video
        }

        public record MessageType(enumMessageType Type, bool Template, bool Att, bool Cap);

        public record SendTextPayload
        {
            public required string ToNum { get; set; }= string.Empty;
            public string Message { get; set; } = "Hello";
            public bool PreviewUrl { get; set; } = false;
        }

        public record WhatsAppMedia
        {
            public string Type { get; set; } = string.Empty;
            public string URL { get; set; } = string.Empty;
            public string ID { get; set; } = string.Empty;
            public string Caption { get; set; }= string.Empty;
        }

        public record WhatsappTemplate
        {
            public string Name { get; set; }=string.Empty;
            public string Code { get; set; } = string.Empty;
            public List<string> Params { get; set; } = new List<string>();
        }

        /// <summary>
        /// This Payload cater for a message
        /// 1. Text Only
        /// 2. Media
        /// 3. Templates
        /// </summary>
        public record SendWhatsAppPayload
        {
            public SendTextPayload SendText { get; set; }
            public enumMessageType MessageType { get; set; }
            public WhatsAppMedia Media { get; set; }
            public WhatsappTemplate Template { get; set; }
        }
    }
}
