using System.Text;
using Microsoft.Extensions.Options;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Exceptions;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappBusiness.CloudApi.Response;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Shared;
using static WhatsappCloudApp.Shared.WhatsappTemplateRecord;

namespace WhatsappCloudApp.Server.Service.Template_Service
{
    public class TemplateService : ITemplateService
    {
        private readonly IMetaService _metaService;
        private readonly WhatsAppBusinessCloudApiConfig _whatsAppConfig;

        public TemplateService(IMetaService metaService, IOptions<WhatsAppBusinessCloudApiConfig> whatsAppConfig)
        {
            _metaService = metaService;
            _whatsAppConfig = whatsAppConfig.Value;
        }

        

        public string GetWAMId(WhatsAppResponse whatsAppResponse)
        {
            // This is to try and get the WAMID

            StringBuilder msgIDsBuilder = new StringBuilder();

            foreach (WhatsappBusiness.CloudApi.Response.Message msg in whatsAppResponse.Messages)
            {
                msgIDsBuilder.Append(msg.Id);
                msgIDsBuilder.Append(", ");
            }

            return msgIDsBuilder.ToString();
        }

        public async Task<dynamic> SendWhatsApp_MediaAsync(SendWhatsAppPayload payload, string id)
        {
            await _metaService.configWhat(id);
            try
            {
                
                // Text Template
                    TextTemplateMessageRequest textMsgPayload = new TextTemplateMessageRequest();
                    textMsgPayload.To = payload.SendText.ToNum;
                    textMsgPayload.Template = new TextMessageTemplate();
                    textMsgPayload.Template.Name = payload.Template.Name;
                    textMsgPayload.Template.Language = new TextMessageLanguage();

                    textMsgPayload.Template.Language.Code =payload.Template.Code;

                    if (payload.Template.Params != null)
                    {// Text Template with params
                     // For Text WhatsappTemplate message with parameters supported component type is body only				
                        textMsgPayload.Template.Components = new List<TextMessageComponent>();

                        var parameters = new List<TextMessageParameter>();

                        foreach (var txt in payload.Template.Params)
                        {
                            var param = new TextMessageParameter()
                            {
                                Type = "text",
                                Text = txt
                            };
                            parameters.Add(param);
                        }

                        textMsgPayload.Template.Components.Add(new TextMessageComponent()
                        {
                            Type = "body",
                            Parameters = parameters
                        });
                    }
                    var result = await _metaService._businessClient.SendTextMessageTemplateAsync(textMsgPayload);
                    string WAMIds = GetWAMId(result);
                   
                    return result;
                
            }
            catch (WhatsappBusinessCloudAPIException ex)
            {
                
                return ex.Message;
            }
        }

    

        public async Task<dynamic> SendWhatsApp_TextAsync(SendWhatsAppPayload payload, string id)
        {
            await _metaService.configWhat(id);
            try
            {

                // Text Template
                TextTemplateMessageRequest textMsgPayload = new TextTemplateMessageRequest();
                textMsgPayload.To = payload.SendText.ToNum;
                textMsgPayload.Template = new TextMessageTemplate();
                textMsgPayload.Template.Name = payload.Template.Name;
                textMsgPayload.Template.Language = new TextMessageLanguage();

                textMsgPayload.Template.Language.Code = payload.Template.Code;

                if (payload.Template.Params != null)
                {// Text Template with params
                 // For Text WhatsappTemplate message with parameters supported component type is body only				
                    textMsgPayload.Template.Components = new List<TextMessageComponent>();

                    var parameters = new List<TextMessageParameter>();

                    foreach (var txt in payload.Template.Params)
                    {
                        var param = new TextMessageParameter()
                        {
                            Type = "text",
                            Text = txt
                        };
                        parameters.Add(param);
                    }

                    textMsgPayload.Template.Components.Add(new TextMessageComponent()
                    {
                        Type = "body",
                        Parameters = parameters
                    });
                }
                var result = await _metaService._businessClient.SendTextMessageTemplateAsync(textMsgPayload);
                string WAMIds = GetWAMId(result);

                return result;

            }
            catch (WhatsappBusinessCloudAPIException ex)
            {

                return ex.Message;
            }
        }
        public async Task<dynamic> SendWhatsApp_TemplateAsync(SendWhatsAppPayload payload, string id)
        {
            
            await _metaService.configWhat(id);
            TextTemplateMessageRequest textMsgPayload = new TextTemplateMessageRequest();
            textMsgPayload.To = payload.SendText.ToNum;
            textMsgPayload.Template = new TextMessageTemplate();
            textMsgPayload.Template.Name = payload.Template.Name;
            textMsgPayload.Template.Language = new TextMessageLanguage();
            textMsgPayload.Template.Language.Code = payload.Template.Code;
           return await _metaService._businessClient.SendTextMessageTemplateAsync(textMsgPayload);
        }


        public async Task<dynamic> WelcomeMessage(string message, string id)
        {
            await _metaService.configWhat(id);

            ConversationalComponentRequest convMsgPayload = new ConversationalComponentRequest();
            convMsgPayload.EnableWelcomeMessage = true;

           
            ConversationalComponentCommand conversationalComponentCommand = new ConversationalComponentCommand();
            conversationalComponentCommand.CommandName = "welcomeCommand";
            conversationalComponentCommand.CommandDescription = "test";
            convMsgPayload.Commands=new List<ConversationalComponentCommand> { conversationalComponentCommand };
            
            
             await _metaService._businessClient.CreateConversationalMessageAsync(convMsgPayload);
            return await _metaService._businessClient.EnableConversationalWelcomeMessageAsync(true);

        }

        public async Task<TemplateResponse> GetAlltemplate(string whatsappid)
        {
            await _metaService.configWhat(whatsappid);
            
            
            var result= await _metaService._businessClient.GetAllTemplatesAsync(_whatsAppConfig.WhatsAppBusinessAccountId);
            return result;
        }

        public async Task<dynamic> GetTemplate(string id)
        {
            await _metaService.configWhat(_whatsAppConfig.WhatsAppBusinessPhoneNumberId);
            // var result = await _metaService._businessClient.GetTemplateByNameAsync(_whatsAppConfig.WhatsAppBusinessAccountId, name);
            var result = await _metaService._businessClient.GetTemplateByIdAsync(id);
            return result;
        }
    }
}
