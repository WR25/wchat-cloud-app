using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;

using Newtonsoft.Json.Linq;
using System.Net;
using System.Text.Json;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Exceptions;
using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappBusiness.CloudApi.Messages.ReplyRequests;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappBusiness.CloudApi.Response;
using WhatsappBusiness.CloudApi.Webhook;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.BlockService;
using WhatsappCloudApp.Server.Service.Conversation_Service;
using WhatsappCloudApp.Server.Service.Files_service;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Shared;
using System.Text.Json;
using WhatsappCloudApp.Server.Service.GoogleSerivce;
using WhatsappCloudApp.Server.Service.NewFolder;
using WhatsappCloudApp.Server.Service.ChatBot_Service;
using Microsoft.AspNetCore.SignalR;
using WhatsappCloudApp.Server.Service.HubService;
using WhatsappCloudApp.Server.Service.Contact_Service;


namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhookController : ControllerBase
    {
        private readonly ILogger<WebhookController> _logger;
        private IWhatsAppBusinessClient _whatsAppBusinessClient;
        private readonly IHostEnvironment _environment;
        private readonly IMetaService _metaService;
        private readonly ITeamService _teamService;
        private readonly WhatsAppBusinessCloudApiConfig _whatsAppConfig;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IBlockService _blockService;
        private readonly IGoogleService _googleService;
        private readonly IConversationService _conversationService;
        private readonly IFilesService _filesService;
        private readonly IContactService _contactService;
        private readonly IChatBotService _chatBotService;
        private readonly string _verifyToken;

        private readonly MyHub hub;
       
        private IWhatsAppBusinessClient _businessClient;

        public WebhookController(ILogger<WebhookController> logger, IWhatsAppBusinessClient whatsAppBusinessClient,
            IOptions<WhatsAppBusinessCloudApiConfig> whatsAppConfig, 
            IHostEnvironment environment, IMetaService metaService, ITeamService teamService,
            IWebHostEnvironment webHostEnvironment, IBlockService blockService,IGoogleService googleService, 
            IConversationService conversationService, IFilesService filesService, IContactService contactService,
            IChatBotService chatBotService, MyHub hub, IConfiguration configuration)
        {
             
            _logger = logger;
            _whatsAppBusinessClient = whatsAppBusinessClient;
            _environment = environment;
            _metaService = metaService;
            _teamService = teamService;
            _whatsAppConfig = whatsAppConfig.Value;
            _webHostEnvironment = webHostEnvironment;
            _blockService = blockService;
            _googleService = googleService;
            _conversationService = conversationService;
            _filesService = filesService;
            _contactService = contactService;
            _chatBotService = chatBotService;
            this.hub = hub;
            _verifyToken = configuration["WhatsAppWebhook:VerifyToken"] ?? string.Empty;
        }


        // Required step for configuring webhook to WhatsApp Cloud API
        // Make sure the verifytoken matches with the hubverifytoken returned from whatsapp.
        [HttpGet]
        public async Task<ActionResult<string>> ConfigureWhatsAppMessageWebhook([FromQuery(Name = "hub.mode")] string hubMode,
                                                                    [FromQuery(Name = "hub.challenge")] int hubChallenge,
                                                                    [FromQuery(Name = "hub.verify_token")] string hubVerifyToken)
        {
            await _metaService.configWhat(_whatsAppConfig.WhatsAppBusinessPhoneNumberId);
            _logger.LogInformation("Results Returned from WhatsApp Server\n");
            _logger.LogInformation($"hub_mode={hubMode}\n");
            _logger.LogInformation($"hub_challenge={hubChallenge}\n");
            _logger.LogInformation($"hub_verify_token={hubVerifyToken}\n");

            if (string.IsNullOrWhiteSpace(_verifyToken))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, "Webhook verify token is not configured.");
            }

            if (!hubVerifyToken.Equals(_verifyToken, StringComparison.Ordinal))
            {
                return Forbid("VerifyToken doesn't match");
            }
            return Ok(hubChallenge);
        }
        [HttpPost]
        public async Task<IActionResult> ReceiveWhatsAppTextMessage([FromBody] JsonDocument messageReceived)
        {
            var root = messageReceived.RootElement;
            string fromwtp= string.Empty;
            try
            {
                fromwtp = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("from").GetString();
                
            }
            catch
            {

            }
            if (await _blockService.IsNumberBlocked(fromwtp))
            {
                return Ok();
            }
            var ms = new Shared.Message();
            var whatsAppId = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("metadata").GetProperty("phone_number_id").GetString();
            _metaService.configWhat(whatsAppId);
            _businessClient = _metaService._businessClient;
            try
            {
                if (messageReceived is null)
                {
                    return BadRequest(new
                    {
                        Message = "Message not received"
                    });
                }
                MediaUrlResponse url;
                byte[] result = null;
                string minetype;
                string rootPath;
                var filename = string.Empty;
                var filePath = string.Empty;
                string caption = string.Empty;
                var myfil = new MyEntityWithFile();
                string folderdriveid=await _teamService.GetTeamFolder(whatsAppId);
                // Message status updates will be triggered in different scenarios

                var changesResult = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value");

                if (changesResult.TryGetProperty("statuses", out var statuses))
                {
                    var messageStatus = Convert.ToString(statuses[0].GetProperty("status"));
                    var idmessage = Convert.ToString(statuses[0].GetProperty("id"));

                    // var messageStatusReceived = JsonSerializer.Deserialize<UserInitiatedMessageSentStatus>(messageReceived);
                    // var messageStatusResults = new List<UserInitiatedStatus>(messageStatusReceived.Entry.SelectMany(x => x.Changes).SelectMany(x => x.Value.Statuses));
                    switch (messageStatus)
                    {
                        case "sent":
                            return Ok(new
                            {
                                Message = $"Message Status Received: {messageStatus}"
                            });
                            break;
                        case "delivered":
                            // Handle delivered status
                            break;
                        case "read":
                            await _conversationService.updatestatuemessage(idmessage);
                            break;
                        default:
                            break;
                    }
                  

                        return Ok(new
                        {
                            Message = $"Message Status Received: {messageStatus}"
                        });
                    

                    // Handle other status types (delivered, read) similarly
                }
                else
                {
                    var messageType = Convert.ToString(root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("type"));

                    switch (messageType)
                    {
                        case "text":
                            // Handle text message
                            var body = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("text").GetProperty("body").GetString();
                            ms = new Shared.Message { From = fromwtp, To = whatsAppId, Type = "text", Body = body, Timestamp = DateTime.Now.ToString() };
                            await _conversationService.ResiveMessage(ms);
                            await _chatBotService.AutoAnswer(ms);

                            return Ok(new
                            {
                                Message = "Text Message received"
                            });

                            break;

                        case "image":
                            var imageMessageReceived = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("image").GetProperty("id").GetString();
                            // Handle image message
                           // Console.WriteLine(imageMessageReceived);

                            url = await _businessClient.GetMediaUrlAsync(imageMessageReceived);
                            Console.WriteLine(url.Url);
                            result = await _businessClient.DownloadMediaAsync(url.Url);
                            minetype = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("image").GetProperty("mime_type").GetString();


                            rootPath = Path.Combine(_environment.ContentRootPath, "Application_Files", whatsAppId, "Mediaresive");

                            // Log the current rootPath
                            

                            if (!Directory.Exists(rootPath))
                            {
                                Directory.CreateDirectory(rootPath);
                            }
                            filename = $"{DateTime.Now:yyyyMMddHHmmssfff}.{_filesService.GetFileExtensionFromMimeType(minetype)}";
                            filePath = Path.Combine(rootPath, filename);
                            
                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await stream.WriteAsync(result, 0, result.Length);
                            }
                            if(folderdriveid != null)
                            {
                                var contact= await _contactService.SearchContact(fromwtp);
                                if (string.IsNullOrEmpty(contact[0].IdFolderDrive))
                                {
                                    var idfolder = await _googleService.CreateFolderAsync(contact[0].FirstName + " " + contact[0].LastName+ " " + contact[0].Email+" " + contact[0]?.IdProject, folderdriveid);
                                    contact[0].IdFolderDrive = idfolder;
                                    await _contactService.UpdateContactasContact(contact[0]);
                                }
                                _googleService.UploadFile(filePath, contact[0].IdFolderDrive);
                            }
                            myfil = new MyEntityWithFile { filePath = filePath, filename = filename, ContentType = minetype };
                            await _filesService.addpathfile(myfil);
                            try
                            {
                                caption = string.IsNullOrEmpty(root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("image").GetProperty("caption").GetString()) ? string.Empty : root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("image").GetProperty("caption").GetString();
                            }
                            catch
                            {
                                caption = string.Empty;
                            }

                            ms = new Shared.Message
                            {
                                From = fromwtp,
                                To = whatsAppId,
                                MimeType = minetype,
                                Type = "image",
                                fileid = myfil.Id,
                                Timestamp = DateTime.Now.ToString(),
                                Caption = caption
                            };
                            await _conversationService.ResiveMessage(ms);



                            return Ok(new
                            {
                                Message = "Image Message received"
                            });

                            // Rest of the image message handling logic
                            break;
                        case "video":
                            var videoMessageReceived = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("video").GetProperty("id").GetString();
                            // Handle image message
                            Console.WriteLine(videoMessageReceived);

                            url = await _businessClient.GetMediaUrlAsync(videoMessageReceived);

                            result = await _businessClient.DownloadMediaAsync(url.Url);
                            minetype = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("video").GetProperty("mime_type").GetString();


                            rootPath = Path.Combine(_environment.ContentRootPath, "Application_Files", whatsAppId, "Mediaresive");

                            // Log the current rootPath
                           

                            if (!Directory.Exists(rootPath))
                            {
                                Directory.CreateDirectory(rootPath);
                            }
                            filename = $"{DateTime.Now:yyyyMMddHHmmssfff}.{_filesService.GetFileExtensionFromMimeType(minetype)}";
                            filePath = Path.Combine(rootPath, filename);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await stream.WriteAsync(result, 0, result.Length);
                            }
                            if (folderdriveid != null)
                            {
                                var contact = await _contactService.SearchContact(fromwtp);
                                if (string.IsNullOrEmpty(contact[0].IdFolderDrive))
                                {
                                    var idfolder = await _googleService.CreateFolderAsync(contact[0].FirstName + " " + contact[0].LastName + " " + contact[0].Email + " " + contact[0]?.IdProject, folderdriveid);
                                    contact[0].IdFolderDrive = idfolder;
                                    await _contactService.UpdateContactasContact(contact[0]);
                                }
                                _googleService.UploadFile(filePath, contact[0].IdFolderDrive);
                            }
                            myfil = new MyEntityWithFile { filePath = filePath, filename = filename, ContentType = minetype };
                            await _filesService.addpathfile(myfil);
                            try
                            {
                                caption = string.IsNullOrEmpty(root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("video").GetProperty("caption").GetString()) ? string.Empty : root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("video").GetProperty("caption").GetString();
                            }
                            catch
                            {
                                caption = string.Empty;
                            }

                            ms = new Shared.Message
                            {
                                From = fromwtp,
                                To = whatsAppId,
                                MimeType = minetype,
                                Type = "video",
                                fileid = myfil.Id,
                                Timestamp = DateTime.Now.ToString(),
                                Caption = caption
                            };
                            await _conversationService.ResiveMessage(ms);


                            return Ok(new
                            {
                                Message = "Video Message received"
                            });


                            // Rest of the image message handling logic
                            break;

                        case "audio":
                            var audioMessageReceived = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("audio").GetProperty("id").GetString();
                            // Handle audio message
                            url = await _businessClient.GetMediaUrlAsync(audioMessageReceived);

                            result = await _businessClient.DownloadMediaAsync(url.Url);
                            minetype = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("audio").GetProperty("mime_type").GetString();
                           

                            rootPath = Path.Combine(_environment.ContentRootPath, "Application_Files", whatsAppId, "Mediaresive");

                            // Log the current rootPath
                         

                            if (!Directory.Exists(rootPath))
                            {
                                Directory.CreateDirectory(rootPath);
                            }
                            filename = $"{DateTime.Now:yyyyMMddHHmmssfff}.{_filesService.GetFileExtensionFromMimeType(minetype)}";
                            filePath = Path.Combine(rootPath, filename);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await stream.WriteAsync(result, 0, result.Length);
                            }

                            myfil = new MyEntityWithFile { filePath = filePath, filename = filename, ContentType = minetype };
                            await _filesService.addpathfile(myfil);
                            try
                            {
                                caption = string.IsNullOrEmpty(root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("audio").GetProperty("caption").GetString()) ? string.Empty : root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("audio").GetProperty("caption").GetString();
                            }
                            catch
                            {
                                caption = string.Empty;
                            }
                            ms = new Shared.Message
                            {
                                From = fromwtp,
                                To = whatsAppId,
                                MimeType = minetype,
                                Type = "audio",
                                fileid = myfil.Id,
                                Timestamp = DateTime.Now.ToString(),
                                Caption = caption

                            };
                            await _conversationService.ResiveMessage(ms);
                            // Console.WriteLine(myfil.Id);
                            return Ok(new
                            {
                                Message = "Audio Message received"
                            });
                            // Rest of the audio message handling logic
                            break;

                        case "document":
                            var documentMessageReceived = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("document").GetProperty("id").GetString();
                            // Handle document message
                            url = await _businessClient.GetMediaUrlAsync(documentMessageReceived);

                            result = await _businessClient.DownloadMediaAsync(url.Url);
                            minetype = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("document").GetProperty("mime_type").GetString();
                            Console.WriteLine($"{minetype} ");

                            rootPath = Path.Combine(_environment.ContentRootPath, "Application_Files", whatsAppId, "Mediaresive");

                            // Log the current rootPath
                            Console.WriteLine($"rootPath: {rootPath}");

                            if (!Directory.Exists(rootPath))
                            {
                                Directory.CreateDirectory(rootPath);
                            }
                            filename = $"{DateTime.Now:yyyyMMddHHmmssfff}.{_filesService.GetFileExtensionFromMimeType(minetype)}";
                            filePath = Path.Combine(rootPath, filename);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await stream.WriteAsync(result, 0, result.Length);
                            }
                            if (folderdriveid != null)
                            {
                                var contact = await _contactService.SearchContact(fromwtp);
                                if (string.IsNullOrEmpty(contact[0].IdFolderDrive))
                                {
                                    var idfolder = await _googleService.CreateFolderAsync(contact[0].FirstName + " " + contact[0].LastName + " " + contact[0].Email + " " + contact[0]?.IdProject, folderdriveid);
                                    contact[0].IdFolderDrive = idfolder;
                                    await _contactService.UpdateContactasContact(contact[0]);
                                }
                                _googleService.UploadFile(filePath, contact[0].IdFolderDrive);
                            }
                            myfil = new MyEntityWithFile { filePath = filePath, filename = filename, ContentType = minetype };
                            await _filesService.addpathfile(myfil);
                            try
                            {
                                caption = string.IsNullOrEmpty(root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("document").GetProperty("caption").GetString()) ? string.Empty : root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("document").GetProperty("caption").GetString();
                            }
                            catch
                            {
                                caption = string.Empty;
                            }
                            ms = new Shared.Message
                            {
                                From = fromwtp,
                                To = whatsAppId,
                                MimeType = minetype,
                                Type = "document",
                                fileid = myfil.Id,
                                Timestamp = DateTime.Now.ToString(),
                                Caption = caption
                            };
                            await _conversationService.ResiveMessage(ms);
                            Console.WriteLine(myfil.Id);
                            return Ok(new
                            {
                                Message = "Document Message received"
                            });
                            // Rest of the document message handling logic
                            break;

                        case "sticker":
                            var stickerMessageReceived = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("sticker").GetProperty("id").GetString();
                            // Handle sticker message
                            url = await _businessClient.GetMediaUrlAsync(stickerMessageReceived);

                            result = await _businessClient.DownloadMediaAsync(url.Url);
                            minetype = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("sticker").GetProperty("mime_type").GetString();
                            Console.WriteLine($"{minetype} ");

                            rootPath = Path.Combine(_environment.ContentRootPath, "Application_Files", whatsAppId, "Mediaresive");

                            // Log the current rootPath
                            Console.WriteLine($"rootPath: {rootPath}");

                            if (!Directory.Exists(rootPath))
                            {
                                Directory.CreateDirectory(rootPath);
                            }
                            filename = $"{DateTime.Now:yyyyMMddHHmmssfff}.{_filesService.GetFileExtensionFromMimeType(minetype)}";
                            filePath = Path.Combine(rootPath, filename);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await stream.WriteAsync(result, 0, result.Length);
                            }

                            myfil = new MyEntityWithFile { filePath = filePath, filename = filename, ContentType = minetype };
                            await _filesService.addpathfile(myfil);

                            ms = new Shared.Message
                            {
                                From = fromwtp,
                                To = whatsAppId,
                                MimeType = minetype,
                                Type = "sticker",
                                fileid = myfil.Id,
                                Timestamp = DateTime.Now.ToString(),

                            };
                            await _conversationService.ResiveMessage(ms);




                            // Rest of the sticker message handling logic
                            break;

                        case "contacts":
                            var contactMessageReceived = JsonSerializer.Deserialize<ContactMessageReceived>(messageReceived);
                            // Handle contact message
                            var contactMessage = new List<ContactMessage>(contactMessageReceived.Entry.SelectMany(x => x.Changes).SelectMany(x => x.Value.Messages));


                            // Rest of the contact message handling logic
                            break;

                        case "location":
                            var locationMessageReceived = JsonSerializer.Deserialize<StaticLocationMessageReceived>(messageReceived);
                            // Handle location message
                            var locationMessage = new List<LocationMessage>(locationMessageReceived.Entry.SelectMany(x => x.Changes).SelectMany(x => x.Value.Messages));


                            // Rest of the location message handling logic
                            break;

                        case "button":
                            var quickReplyMessageReceived = JsonSerializer.Deserialize<QuickReplyButtonMessageReceived>(messageReceived);
                            // Handle quick reply button message
                            var quickReplyButtonMessage = new List<QuickReplyButtonMessage>(quickReplyMessageReceived.Entry.SelectMany(x => x.Changes).SelectMany(x => x.Value.Messages));


                            // Rest of the quick reply button message handling logic
                            break;

                        case "interactive":
                            var getInteractiveType = Convert.ToString(root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("interactive").GetProperty("type"));

                            if (getInteractiveType.Equals("button_reply"))
                            {
                                var replyMessageReceived = JsonSerializer.Deserialize<ReplyButtonMessageReceived>(messageReceived);
                                // Handle reply button message
                                var replyButtonMessage = new List<ReplyButtonMessage>(replyMessageReceived.Entry.SelectMany(x => x.Changes).SelectMany(x => x.Value.Messages));


                                // Rest of the reply button message handling logic
                            }
                            else if (getInteractiveType.Equals("list_reply"))
                            {
                                var listReplyMessageReceived = JsonSerializer.Deserialize<ListReplyButtonMessageReceived>(messageReceived);
                                // Handle list reply button message
                                var listReplyButtonMessage = new List<ListReplyButtonMessage>(listReplyMessageReceived.Entry.SelectMany(x => x.Changes).SelectMany(x => x.Value.Messages));


                                // Rest of the list reply button message handling logic
                            }

                            // Rest of the interactive message handling logic
                            break;
                    }

                    // Continue with the rest of your logic
                }

                return Ok();
            }
            catch (WhatsappBusinessCloudAPIException ex)
            {

                return StatusCode((int)HttpStatusCode.InternalServerError, ex);
            }

        }
    }











}

