using System.Net;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Files_service
{
    public interface IFilesService
    {
        public Task<int?>Uploadfile(IFormFile file);
        public Task<MyEntityWithFile> GetFileData(int fileId);
        public Task<MyEntityWithFile> addpathfile(MyEntityWithFile file);
        public string GetFileExtensionFromMimeType(string mimeType);



    }
}
