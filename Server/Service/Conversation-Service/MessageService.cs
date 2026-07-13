using ImageMagick.ImageOptimizers;
using SixLabors.ImageSharp.Formats.Jpeg;
using System.IO.Compression;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using Xabe.FFmpeg;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Conversation_Service
{
    public class MessageService : IMessageService
    {
        private readonly DataContext _dataContext;

        public MessageService(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public byte[] CompressFile(byte[] fileData, string fileName)
        {
            using (var outputStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(outputStream, ZipArchiveMode.Create, leaveOpen: true))
                {
                    var entry = archive.CreateEntry(fileName, CompressionLevel.Optimal);
                    using (var entryStream = entry.Open())
                    {
                        entryStream.Write(fileData, 0, fileData.Length);
                    }
                }

                return outputStream.ToArray();
            }
        }

        public byte[] CompressImage(byte[] imageData, int maxWidth, int maxHeight)
        {
            using (var image = Image.Load(imageData))
            {
                image.Mutate(x => x.Resize(new ResizeOptions
                {
                    Size = new Size(maxWidth, maxHeight),
                    Mode = ResizeMode.Max
                }));

                using (var outputStream = new MemoryStream())
                {
                    image.Save(outputStream, new JpegEncoder());
                    return outputStream.ToArray();
                }
            }
        }
        public async Task<byte[]> CompressVideoAsync(byte[] videoData, int bitrate)
        {
            ////FFmpeg.ExecutablesPath = "path_to_ffmpeg_executables"; // Set the path to your FFmpeg executables

            //using (var inputStream = new MemoryStream(videoData))
            //using (var outputStream = new MemoryStream())
            //{
            //    await FFmpeg.Conversions.New().SetOutput(inputStream)
            //        .SetVideoBitrate(bitrate)
            //        .SetOutput(outputStream)
            //        .Start();

            //    return outputStream.ToArray();
            //}
            return null;
        }
        public async Task Compressvideo(byte videodata)
        {
            
        }

        public Task<int> uploadfile(Message file)
        {
            throw new NotImplementedException();
        }

        public  string GetMimeType(string fileName)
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
