using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Conversation_Service
{
    public interface IMessageService
    {
        byte[] CompressFile(byte[] fileData, string fileName);
        // void CompressImg(Stream fileData);
        public byte[] CompressImage(byte[] imageData, int maxWidth, int maxHeight);
        public Task<byte[]> CompressVideoAsync(byte[] videoData, int bitrate);
        public string GetMimeType(string fileName);
        public Task<int> uploadfile(Message file);

        
        
    }
}
