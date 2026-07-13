using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.ChatBot_Service
{
    public interface IChatBotService
    {
        Task<ChatBot> GetChatBotAsync(int id);
        Task<ChatBot> AddChatBotAsync(ChatBot chatBot);
        Task<ChatBot> UpdateChatBotAsync(ChatBot chatBot);
        Task DeleteChatBotAsync(int id);
        Task<bool> AutoAnswer(Message message);
    }
}
