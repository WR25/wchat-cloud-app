using WhatsappBusiness.CloudApi.Response;
using WhatsappCloudApp.Shared;
using static WhatsappCloudApp.Shared.WhatsappTemplateRecord;

namespace WhatsappCloudApp.Server.Service.Template_Service
{
    public interface ITemplateService
    {
        Task<dynamic> SendWhatsApp_TextAsync(SendWhatsAppPayload payload,string id);
        Task<dynamic> SendWhatsApp_MediaAsync(SendWhatsAppPayload payload, string id);
        Task<dynamic> WelcomeMessage(string message, string id);
        Task<TemplateResponse> GetAlltemplate(string whatsappid);
        Task<dynamic> GetTemplate(string id);
        // Task<dynamic> CreateTemplateMessage(string idPhoneNumberId);
    }
}
