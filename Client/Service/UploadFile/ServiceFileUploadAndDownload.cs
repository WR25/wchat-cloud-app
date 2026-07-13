using Microsoft.AspNetCore.Components.Forms;
using Microsoft.VisualBasic;
using WhatsappCloudApp.Client.Service.ConversationService;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Client.Service.UploadFile
{
    public class ServiceFileUploadAndDownload:IServiceFileUploadAndDownload
    {
        private readonly IConversationService _service;

        public ServiceFileUploadAndDownload(IConversationService service)
        {
            _service = service;
        }
        public async Task<Conversation> UploadFiles(IBrowserFile selectedFile, string from, string to, string captin)
        {

            
            if (selectedFile != null)
                {
                    
                    using (var stream = selectedFile.OpenReadStream(1024 * 1024 * 100))
                    {


                        // Read the stream and create a Message instance
                        var ms = await CreateMessageFromStream(stream, selectedFile.Name,  from,  to,  captin);

                        // Add the Message instance to the list
                        GC.Collect();
                        return await _service.addMessage(ms);
                    }


            }
            else
            {
                throw new Exception();
            }
            
            
        }
        public async Task<Message> CreateMessageFromStream(Stream stream, string fileName,string from,string to,string captin)
        {
            using (var memoryStream = new MemoryStream())
            {
                // Set buffer size to 512 KB.
                int bufferSize = 512 * 1024;
                byte[] buffer = System.Buffers.ArrayPool<byte>.Shared.Rent(bufferSize);
                int bytesRead;
                long totalBytesRead = 0;

                try
                {
                    while ((bytesRead = await stream.ReadAsync(buffer)) != 0)
                    {
                        totalBytesRead += bytesRead;
                        
                        await memoryStream.WriteAsync(buffer, 0, bytesRead);
                    }

                    // Reset the memory stream position to the beginning
                    memoryStream.Position = 0;

                    // Create a Message instance with the stream data
                    var ms = new Message
                    {
                        From = from,
                        To = to,
                        Timestamp = DateTime.Now.ToString(),
                        Caption = captin,
                        data = memoryStream.ToArray(),
                        Filename = fileName,
                        MimeType = GetMimeType(fileName)
                    };
                    Console.WriteLine("data : " + ms.data);
                    Console.WriteLine("name : " + ms.Filename);
                    GC.Collect();
                    return ms;
                }
                finally
                {
                    System.Buffers.ArrayPool<byte>.Shared.Return(buffer);
                }
            }



        }
        public static string GetMimeType(string fileName)
        {
            string extension = Path.GetExtension(fileName)?.ToLower();

            switch (extension)
            {
                // Images
                case ".jpg":
                case ".jpeg":
                    return "image/jpeg";
                case ".png":
                    return "image/png";
                case ".gif":
                    return "image/gif";
                case ".bmp":
                    return "image/bmp";
                case ".svg":
                    return "image/svg+xml";
                case ".webp":
                    return "image/webp";

                // Audio
                case ".mp3":
                    return "audio/mpeg";
                case ".ogg":
                    return "audio/ogg";
                case ".wav":
                    return "audio/wav";

                // Video
                case ".mp4":
                    return "video/mp4";
                case ".webm":
                    return "video/webm";
                //case ".ogg":
                //    return "video/ogg";

                // Documents
                case ".pdf":
                    return "application/pdf";
                case ".doc":
                case ".docx":
                    return "application/msword";
                case ".xls":
                case ".xlsx":
                    return "application/vnd.ms-excel";
                case ".ppt":
                case ".pptx":
                    return "application/vnd.ms-powerpoint";

                // Text
                case ".txt":
                    return "text/plain";
                case ".html":
                    return "text/html";
                case ".xml":
                    return "application/xml";
                case ".json":
                    return "application/json";

                // Archives
                case ".zip":
                    return "application/zip";
                case ".tar":
                    return "application/x-tar";
                case ".gz":
                    return "application/gzip";

                // Fonts
                case ".ttf":
                    return "font/ttf";
                case ".otf":
                    return "font/otf";
                case ".woff":
                case ".woff2":
                    return "font/woff";

                default:
                    // Fallback for unknown types
                    return "application/octet-stream";
            }
        }

    }
}
