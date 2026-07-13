using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Services;
using Google.Apis.Util;
using Google.Apis.Util.Store;
using System;
using System.IO;
using System.Threading;

namespace WhatsappCloudApp.Server.Service.GoogleSerivce
{
    public class GoogleService : IGoogleService
    {
        private static string[] Scopes = { DriveService.Scope.Drive };
        private static string ApplicationName = "testdrive";

        public async Task<string> CreateFolderAsync(string folderName, string parentFolderId)
        {
            ServiceAccountCredential credential;
            using (var stream = new FileStream("credentials.json", FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream)
                    .CreateScoped(Scopes)
                    .UnderlyingCredential as ServiceAccountCredential;
            }

            var service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,
            });

            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = folderName,
                MimeType = "application/vnd.google-apps.folder",
                Parents = new List<string> { parentFolderId }
            };

            var request = service.Files.Create(fileMetadata);
            request.Fields = "id";
            var file = await request.ExecuteAsync();

            // Uncomment the following line to see the folder ID in the console.
            // Console.WriteLine("Folder created successfully. Folder ID: " + file.Id);

            return file.Id;
        }

        public void UploadFile(string filePath, string folderId)
        {
            ServiceAccountCredential credential;
            using (var stream = new FileStream("credentials.json", FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream)
                    .CreateScoped(Scopes)
                    .UnderlyingCredential as ServiceAccountCredential;
            }

            var service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,
            });

            var fileMetadata = new Google.Apis.Drive.v3.Data.File()
            {
                Name = Path.GetFileName(filePath),
                Parents = new List<string> { folderId }
            };

            FilesResource.CreateMediaUpload request;
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                request = service.Files.Create(fileMetadata, stream, "application/octet-stream");
                request.Fields = "id";
                request.Upload();
            }

            var file = request.ResponseBody;
            //Console.WriteLine("File uploaded successfully. File ID: " + file.Id);
        }
    }
}
