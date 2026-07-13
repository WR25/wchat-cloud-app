namespace WhatsappCloudApp.Client.Service.SignalRService
{
    public interface ISignalRService
    {
        
        public event Action<Message> MessageReceived;

        public event Action<List<string>> ListUsers;
        Task ConnectAsync();
        Task JoinGroupAsync(string groupName);
        Task LeaveGroupAsync();
        Task LeaveGroupConversationAsync();
        Task SendMessageToGroupAsync( Message message);
        Task SendMediaToGroupAsync( MediaResponeForWtp message);
       

        Task ConnectAsyncConversation();
    }
}
