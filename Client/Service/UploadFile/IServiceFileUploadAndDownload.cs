using Microsoft.AspNetCore.Components.Forms;

namespace WhatsappCloudApp.Client.Service.UploadFile
{
    public interface IServiceFileUploadAndDownload
    {
        public Task<Conversation> UploadFiles(IBrowserFile selectedFile, string from, string to, string captin);
    }
}
