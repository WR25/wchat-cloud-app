namespace WhatsappCloudApp.Client.Service.CHatBotService
{
    public interface ICHatBotService
    {
        
        Task<ChatBot> GetChatBotAsync(int id);
        Task<ChatBot> AddChatBotAsync(ChatBot chatBot);
        Task<ChatBot> UpdateChatBotAsync(ChatBot chatBot);
        Task DeleteChatBotAsync(int id);
    }
}
