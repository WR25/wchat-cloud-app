namespace WhatsappCloudApp.Server.Service.GoogleSerivce
{
    public interface IGoogleService
    {
        void UploadFile(string filePath, string folderId);
        Task<string> CreateFolderAsync(string folderName, string parentFolderId);
    }
}
