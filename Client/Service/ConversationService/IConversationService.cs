namespace WhatsappCloudApp.Client.Service.ConversationService
{
    public interface IConversationService
    {
        public List<Conversation> Conversations { get; set; }
        Task GetConversations(string idwhatsapp);
        Task<Conversation> addMessage(Message message);
       
        Task UpdateConversation(ConversationDTO conversation);
        Task<Conversation> GetConversation(ConversationDTO conversation);
        Task<Conversation> SendVoiceMessage(VoiceMessage message);
        Task<Conversation> Sendmediatowtp(MediaResponeForWtp mediaResponeForWtp);


        Task<Conversation> UploadFile(MyEntityWithFile myEntityWithFile);
        Task downloadfile(int id);
    }
}
