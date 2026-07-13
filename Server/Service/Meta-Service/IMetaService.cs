using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappBusiness.CloudApi.Webhook;



namespace WhatsappCloudApp.Server.Service.Meta_Service
{
    public interface IMetaService
    {
        public IWhatsAppBusinessClient _businessClient { get; set; }
        public Task configWhat(string PhoneNumberId);
        public Task<string> SendAuthoficationcode(string code, string Phone);
    }
}
