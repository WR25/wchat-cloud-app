using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Extensions;
using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappBusiness.CloudApi.Messages.Requests;

namespace WhatsappCloudApp.Server.Service.Meta_Service
{
    public class MetaService : IMetaService
    {
        private WhatsAppBusinessCloudApiConfig _businessCloudApiConfig;
        public IWhatsAppBusinessClient _businessClient { get; set; }

        
        public MetaService(WhatsAppBusinessCloudApiConfig businessCloudApiConfig,IWhatsAppBusinessClient businessClient)
        {
            _businessCloudApiConfig = businessCloudApiConfig;
            _businessClient = businessClient;
        }




        public Task configWhat(string PhoneNumberId)
        {
            if (!string.IsNullOrWhiteSpace(PhoneNumberId))
            {
                _businessCloudApiConfig.WhatsAppBusinessPhoneNumberId = PhoneNumberId;
            }
            var httpClient = new HttpClient();

            httpClient.BaseAddress = WhatsAppBusinessRequestEndpoint.BaseAddress;

            //create WhatsAppBusiness API client instance
             _businessClient = new WhatsAppBusinessClient(httpClient, _businessCloudApiConfig);
              return Task.CompletedTask;
        }

        public async Task<string> SendAuthoficationcode(string code, string Phone)
        {
            AuthenticationTemplateMessageRequest authenticationTemplateMessageRequest = new AuthenticationTemplateMessageRequest();
            authenticationTemplateMessageRequest.To = Phone;
            authenticationTemplateMessageRequest.Template = new AuthenticationMessageTemplate();
            authenticationTemplateMessageRequest.Template.Name = "testaute";
            authenticationTemplateMessageRequest.Template.Language = new AuthenticationMessageLanguage();
            authenticationTemplateMessageRequest.Template.Language.Code = LanguageCode.English;
            authenticationTemplateMessageRequest.Template.Components = new List<AuthenticationMessageComponent>()
                {
                    new AuthenticationMessageComponent()
                    {
                        Type = "body",
                        Parameters = new List<AuthenticationMessageParameter>()
                        {
                            new AuthenticationMessageParameter()
                            {
                                Type = "text",
                                Text = code // One time password value
							}
                        }
                    },
                    new AuthenticationMessageComponent()
                    {
                        Type = "button",
                        SubType = "url",
                        Index = 0,
                        Parameters = new List<AuthenticationMessageParameter>()
                        {
                            new AuthenticationMessageParameter()
                            {
                                Type = "text",
                                Text = code // One time password value
							}
                        }
                    }
                };
            await configWhat(_businessCloudApiConfig.WhatsAppBusinessPhoneNumberId);
            var response = await _businessClient.SendAuthenticationMessageTemplateAsync(authenticationTemplateMessageRequest);
            return response.ToString();
        }
    }
}
