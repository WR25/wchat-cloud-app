using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Conversation_Service
{
    public interface IConversationService
    {
        Task<List<Conversation>> GetConversations(string IdWhatsapp);
        Task<Conversation> GetConversationByPhone(ConversationDTO conversation);
        Task<Conversation> AddMessageinConversation(Message message);
        Task<Conversation> ResiveMessage(Message message);
        Task<Conversation> UpdateConversation(ConversationDTO conversation);
        Task<bool> Exist(string IdWhatsapp);
        Task<Message> AddMessageinConversationHub(Message message);

        Task<Message> AddMessageMediainConversationHub(MediaResponeForWtp mediaResponeForWtp);
        Task<ConversationDTO>GetConversationDTO(string id);
        Task<Conversation> GetConversationById(int id);
        Task<List<Message>> AddMessagesExcel(List<Contact>contacts,Message message);
        Task<Message> updatestatuemessage(string id);


    }
}
