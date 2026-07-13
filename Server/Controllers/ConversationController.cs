using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WhatsappCloudApp.Shared;
using WhatsappCloudApp.Server.Service.Conversation_Service;
using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappBusiness.CloudApi;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappBusiness.CloudApi.Media.Requests;
using System.Collections;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.Extensions.FileProviders;
using Azure;
using WhatsappCloudApp.Server.Service.Files_service;
using WhatsappCloudApp.Server.Data;
using System.Text.Json;
using System.Net;
using WhatsappBusiness.CloudApi.Exceptions;
using WhatsappBusiness.CloudApi.Webhook;
using Radzen.Blazor;
using System;
using WhatsappBusiness.CloudApi.Response;
using WhatsappCloudApp.Server.Service.HubService;
using Microsoft.AspNetCore.SignalR;
using Polly;
using WhatsappCloudApp.Server.Service.BlockService;

namespace WhatsappCloudApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConversationController : ControllerBase
    {
        private readonly IHostEnvironment _environment;
        private readonly IConversationService _conversationService;
        private readonly IMetaService _metaService;
        private readonly IFilesService _filesService;
        private readonly IHubContext<MyHub> _hubContext;
        private readonly IHubContext<ConversationHubwtp> _conversationhub;
        private readonly IBlockService _blockService;
        private readonly ConversationHubwtp conversationHubwtp;
        private readonly WhatsAppBusinessCloudApiConfig _businessCloudApiConfig;
        private IWhatsAppBusinessClient _businessClient;

        public ConversationController(IHostEnvironment environment, IConversationService conversationService, WhatsAppBusinessCloudApiConfig businessCloudApiConfig, IWhatsAppBusinessClient businessClient,
            IMetaService metaService,IFilesService filesService, IHubContext<MyHub> hubContext, IHubContext<ConversationHubwtp> conversationhub,IBlockService blockService)
        {
            _environment = environment ?? throw new ArgumentNullException(nameof(environment));
            _conversationService = conversationService;
            _metaService = metaService;
            _filesService = filesService;
            _hubContext = hubContext;
            _conversationhub = conversationhub;
            _blockService = blockService;
            this.conversationHubwtp = conversationHubwtp;
            _businessCloudApiConfig = businessCloudApiConfig;

            _businessClient = businessClient;

            

        }
        [HttpPost("ggtest")]
        public async Task<IActionResult> testhub(MediaResponeForWtp mediaResponeForWtp)
        {
            return Ok( await _conversationService.AddMessageMediainConversationHub(mediaResponeForWtp));
        }




        [HttpGet("singleConversation/{id}")]
        public async Task<IActionResult> Getsingle(int id)
        {
            var result = await _conversationService.GetConversationById(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("{IdWhatsapp}")]
        public async Task<ActionResult<List<Conversation>>> Get(string IdWhatsapp)
        {
            if (!await _conversationService.Exist(IdWhatsapp))
                return NotFound("this Id Whatsapp have no conversation yet");
            var result = await _conversationService.GetConversations(IdWhatsapp); 
            return Ok(result);
        }


        [HttpPost("phone")]
        public async Task<IActionResult> getconversation(ConversationDTO conversation)
        {
            var result = await _conversationService.GetConversationByPhone(conversation);
            if (result == null)
                return NotFound();
            return Ok(result);
        }
        //[HttpPost]
        //public async Task<IActionResult> AddMessage(Shared.Message message)
        //{
        //    var result = await _conversationService.AddMessageinConversation(message);
        //    if (result == null)
        //        return BadRequest("something wrong");

        //    TextMessageRequest textMessageRequest = new TextMessageRequest();
        //    textMessageRequest.To = message.To;
        //    textMessageRequest.Text = new WhatsAppText();
        //    textMessageRequest.Text.Body = message.Body;
        //    textMessageRequest.Text.PreviewUrl = false;
            

           
        //    configWhat(message.From);
        //    var results = await _businessClient.SendTextMessageAsync(textMessageRequest);

        //    return Ok(result);

        //}

        

        //[HttpPost("voicemessage")]
        //public async Task<IActionResult> SendVoiceMessage(VoiceMessage voiceMessage)
        //{
            
        //    configWhat(voiceMessage.From);
        //    try
        //    {
                

        //        var fileName = "voicemessage_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".mp3";

        //        // Log the current ContentRootPath
        //        Console.WriteLine($"ContentRootPath: {_environment.ContentRootPath}");

        //        var rootPath = Path.Combine(_environment.ContentRootPath, "Application_Files", "MediaUploads");

        //        // Log the current rootPath
        //        Console.WriteLine($"rootPath: {rootPath}");

        //        if (!Directory.Exists(rootPath))
        //        {
        //            Directory.CreateDirectory(rootPath);
        //        }

        //        var filePath = Path.Combine(rootPath, fileName);

        //        using (var stream = new FileStream(filePath, FileMode.Create))
        //        {
        //            await stream.WriteAsync(voiceMessage.datavoice, 0, voiceMessage.datavoice.Length);
        //        }





        //        var uploadMediaRequest = new UploadMediaRequest
        //        {

        //            File = filePath,
        //            Type = voiceMessage.MimeType
        //        };
        //        var uploadMediaResult = await _businessClient.UploadMediaAsync(uploadMediaRequest);

        //        Console.WriteLine("id audio : " + uploadMediaResult.MediaId);

        //        MediaAudio mediaAudio = new MediaAudio();

        //        mediaAudio.Id = uploadMediaResult.MediaId;
                

        //        AudioMessageByIdRequest audioMessageByIdRequest = new AudioMessageByIdRequest();

        //        audioMessageByIdRequest.Audio = mediaAudio;
                

        //        audioMessageByIdRequest.To = "212632443299";

        //        var finalresult = await _businessClient.SendAudioAttachmentMessageByIdAsync(audioMessageByIdRequest);

        //        Console.WriteLine(finalresult.MessagingProduct);
        //        GC.Collect();
        //        var myfile = await _filesService.addpathfile(new MyEntityWithFile { filename = fileName, filePath = filePath });
        //        var ms = new Shared.Message { From = voiceMessage.From, To = voiceMessage.To, MimeType = voiceMessage.MimeType, Type = "audio", data = voiceMessage.datavoice,fileid=myfile.Id };
                
        //        var respone = await _conversationService.AddMessageinConversation(ms);
        //        return Ok(respone);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception instead of throwing a new one
        //        Console.WriteLine(ex.Message);
        //        return StatusCode(500, "Internal Server Error");
        //    }
        //}

        [HttpGet("download")]
        public async Task<IActionResult> downloadfilewhat(string id)
        {
            
            var WhatsAppBusinessPhoneNumberId = _businessCloudApiConfig.WhatsAppBusinessPhoneNumberId;
            
            configWhat(WhatsAppBusinessPhoneNumberId);
            var respone = await _businessClient.GetMediaUrlAsync(id);
            var result =await _businessClient.DownloadMediaAsync(respone.Url);
           
            return Ok(result.Length);
        }


        [HttpPost("sendFile")]
        public async Task<IActionResult> sendfile( MediaResponeForWtp mediaResponeForWtp)
        {

           
            
            configWhat(mediaResponeForWtp.from);
            try
            {
                return Ok (await _conversationService.AddMessageMediainConversationHub(mediaResponeForWtp));
               
            }
            catch (Exception ex)
            {
                // Log the exception instead of throwing a new one
                Console.WriteLine(ex.Message);
                return StatusCode(500, "Internal Server Error");
            }
        }


        //[HttpPost("sendstk")]
        //public async Task<IActionResult>sendsticker(MediaResponeForWtp mediaResponeForWtp)
        //{
        //    return Ok(mediaResponeForWtp);
        //}
        //[HttpPost("uploadstk")]
        //public async Task<IActionResult> uploadsticker(string id)
        //{
        //    configWhat("<PHONE_NUMBER_ID_FROM_CONFIG>");
        //    return Ok();
        //}










        [HttpPost("resive")]
        public async Task<IActionResult> ReceiveWhatsAppTextMessage([FromBody] JsonDocument messageReceived)
        {
            var root = messageReceived.RootElement;
            var fromwtp = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("from").GetString();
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
                // Message status updates will be triggered in different scenarios

                var changesResult = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value");

                if (changesResult.TryGetProperty("statuses", out var statuses))
                {
                    var messageStatus = Convert.ToString(statuses[0].GetProperty("status"));

                    if (messageStatus.Equals("sent"))
                    {
                        var messageStatusReceived = JsonSerializer.Deserialize<UserInitiatedMessageSentStatus>(messageReceived);
                        var messageStatusResults = new List<UserInitiatedStatus>(messageStatusReceived.Entry.SelectMany(x => x.Changes).SelectMany(x => x.Value.Statuses));


                        return Ok(new
                        {
                            Message = $"Message Status Received: {messageStatus}"
                        });
                    }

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

                            
                            

                            break;

                        case "image":
                            var imageMessageReceived = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("image").GetProperty("id").GetString();
                            // Handle image message
                            Console.WriteLine(imageMessageReceived);

                            url = await _businessClient.GetMediaUrlAsync(imageMessageReceived);

                            result = await _businessClient.DownloadMediaAsync(url.Url);
                            minetype = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("image").GetProperty("mime_type").GetString();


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
                            Console.WriteLine(myfil.Id);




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
                            Console.WriteLine(myfil.Id);




                            // Rest of the image message handling logic
                            break;

                        case "audio":
                            var audioMessageReceived = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("audio").GetProperty("id").GetString();
                            // Handle audio message
                            url = await _businessClient.GetMediaUrlAsync(audioMessageReceived);

                            result = await _businessClient.DownloadMediaAsync(url.Url);
                            minetype = root.GetProperty("entry")[0].GetProperty("changes")[0].GetProperty("value").GetProperty("messages")[0].GetProperty("audio").GetProperty("mime_type").GetString();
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
                            Console.WriteLine(myfil.Id);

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



        














        void configWhat(string PhoneNumberId)
        {
            if (!string.IsNullOrWhiteSpace(PhoneNumberId))
            {
                _businessCloudApiConfig.WhatsAppBusinessPhoneNumberId = PhoneNumberId;
            }
            var httpClient = new HttpClient();
            
            httpClient.BaseAddress = WhatsAppBusinessRequestEndpoint.BaseAddress;

            //create WhatsAppBusiness API client instance
            _businessClient = new WhatsAppBusinessClient(httpClient, _businessCloudApiConfig);
        }
        



        
    }
}
