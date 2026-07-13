using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Conversation_Service
{
    public interface ITemplateService
    {
        Task<TemplateMessage> CreateAsync(TemplateMessage templateMessage);
        Task<TemplateMessage> UpdateAsync(TemplateMessage templateMessage);
        Task DeleteAsync(int id);
        Task<List<TemplateMessage>> GetAll();
        Task<TemplateMessage>GetTemplateWhiteTage(string tags);
        

    }
}
