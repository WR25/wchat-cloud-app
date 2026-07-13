
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Files_service
{
    public class FilesService : IFilesService
    {
        private readonly DataContext _dataContext;

        public FilesService(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public async Task<int?> Uploadfile(IFormFile file)
        {
            
                if (file == null || file.Length == 0)
                {
                    // Handle invalid file
                    return null;
                }

                using (var stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    var gg = new MyEntityWithFile();
                    gg.File = stream.ToArray();
                    gg.filename= file.FileName;
                    await _dataContext.MyEntityWithFiles.AddAsync(gg);
                    await _dataContext.SaveChangesAsync();
                    
                    return gg.Id;

                }
            
            
        }
        public async Task<MyEntityWithFile> GetFileData(int fileId)
        {
            return await _dataContext.MyEntityWithFiles.Where(x=> x.Id==fileId).FirstOrDefaultAsync();
        }

        public async Task<MyEntityWithFile> addpathfile(MyEntityWithFile file)
        {
            await _dataContext.MyEntityWithFiles.AddAsync(file);

            await _dataContext.SaveChangesAsync();
            return file;
        }

        public string GetFileExtensionFromMimeType(string mimeType)
        {
            switch (mimeType)
            {
                case "audio/aac":
                    return ".aac";
                case "audio/mp4":
                    return ".mp4";
                case "audio/mpeg":
                    return ".mp3";
                case "audio/amr":
                    return ".amr";
                case "audio/ogg":
                    return ".ogg";
                 case "audio/ogg; codecs=opus":
                    return ".opus";
                case "text/plain":
                    return ".txt";
                case "application/pdf":
                    return ".pdf";
                case "application/vnd.ms-powerpoint":
                    return ".ppt";
                case "application/msword":
                    return ".doc";
                case "application/vnd.ms-excel":
                    return ".xls";
                case "application/vnd.openxmlformats-officedocument.wordprocessingml.document":
                    return ".docx";
                case "application/vnd.openxmlformats-officedocument.presentationml.presentation":
                    return ".pptx";
                case "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet":
                    return ".xlsx";
                case "image/jpeg":
                    return ".jpg";
                case "image/png":
                    return ".png";
                case "image/webp":
                    return ".webp";
                case "video/mp4":
                    return ".mp4";
                case "video/3gp":
                    return ".3gp";
                default:
                    return ".dat"; // Default extension for unknown mimetypes
            }
        }
    }
}
