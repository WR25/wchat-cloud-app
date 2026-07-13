using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Service.Phone_Service;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.Contact_Service;
using WhatsappCloudApp.Shared;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappCloudApp.Server.Service.Meta_Service;
using Phone = WhatsappCloudApp.Shared.Phone;
using Message = WhatsappCloudApp.Shared.Message;
using Contact = WhatsappCloudApp.Shared.Contact;
using Microsoft.AspNetCore.SignalR;
using WhatsappCloudApp.Server.Service.HubService;
using Azure;
using WhatsappBusiness.CloudApi.Response;
using System.Text.RegularExpressions;
using WhatsappBusiness.CloudApi.Exceptions;

namespace WhatsappCloudApp.Server.Service.Conversation_Service
{
    public class ConversationService : IConversationService
        
    {
        private readonly DataContext _dataContext;
        private readonly IContactService _contactService;
        private readonly IPhoneService _phoneService;
        private readonly IHubContext<HubGroupConversation> _conversationhub;
        private readonly IMetaService _metaService;

        public ConversationService(DataContext dataContext,IContactService contactService,IPhoneService phoneService, 
            IHubContext<HubGroupConversation> conversationhub,
            IMetaService metaService)
        {
            _dataContext = dataContext;
            _contactService = contactService;
            _phoneService = phoneService;
            _conversationhub = conversationhub;
            _metaService = metaService;
        }
        public async Task<Conversation> AddMessageinConversation(Message message)
        {
            
                await _dataContext.Messages.AddAsync(message);
                await _dataContext.SaveChangesAsync();
                var messages = await _dataContext.Messages.ToListAsync();
                Message lastmessage;
                if (messages.Any())
                {
                    lastmessage = messages.Where(x => x.To == message.To).Last();

                    // Rest of your code...

                    if (lastmessage == null)
                    {
                        // Handle the case when no messages are found
                        throw new Exception("No messages found.");
                    }

                    // Rest of your code...
                }
                else
                {
                    // Handle the case when no messages are found
                    throw new Exception("No messages found.");
                }






                if (lastmessage == null)
                {
                    // Handle the case when no messages are found
                    // You might want to log this or throw an exception based on your requirements
                    throw new Exception("No messages found.");
                }

            
            var search = await _contactService.SearchContact(message.To);
            var contact=search.FirstOrDefault();
                if (contact == null)
                {
                
                    contact = new Contact { FirstName = "unknown" };
                    var phone=await _phoneService.AddNewPhone(new Phone { Numberphone = message.To });
                   
                    
                    
                    contact.Phones.Add(phone.Last());
                    var contactlist=await _dataContext.Contacts.AddAsync(contact);
                    await _dataContext.SaveChangesAsync();
                    
                    var value = new Conversation { from = message.To, To = message.From, Contact = contact };
                    value.Messages.Add(lastmessage);
                    await _dataContext.Conversations.AddAsync(value);
                    await _dataContext.SaveChangesAsync();
                    var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.From).FirstOrDefaultAsync();

                    team.Conversations.Add(value);
                    _dataContext.Teams.Update(team);
                    await _dataContext.SaveChangesAsync();
                    return value;
                }
                else
                {
                    var conversation = await _dataContext.Conversations.FirstOrDefaultAsync(x => x.Contact.Id == contact.Id && x.To==message.From);

                    if (conversation == null)
                    {
                        var value = new Conversation { from = message.To, To = message.From, Contact = contact };

                        Message ms = lastmessage;
                        value.Messages.Add(ms);
                        await _dataContext.Conversations.AddAsync(value);
                        await _dataContext.SaveChangesAsync();
                        var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.From).FirstOrDefaultAsync();

                        team.Conversations.Add(value);
                        _dataContext.Teams.Update(team);
                        await _dataContext.SaveChangesAsync();
                        return value;
                    }
                    else
                    {
                        conversation.Messages.Add(lastmessage);
                        
                        await _dataContext.SaveChangesAsync();
                        return conversation;
                    }
                }
            

        }

        public async Task<Message> AddMessageinConversationHub(Message message)
        {  
            
            await _dataContext.Messages.AddAsync(message);
            try
            {
                await _dataContext.SaveChangesAsync();
            }catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            var messages = await _dataContext.Messages.ToListAsync();
            Message lastmessage;
            if (messages.Any())
            {
                lastmessage = messages.Where(x => x.To == message.To).Last();

                // Rest of your code...

                if (lastmessage == null)
                {
                    // Handle the case when no messages are found
                    throw new Exception("No messages found.");
                }

                // Rest of your code...
            }
            else
            {
                // Handle the case when no messages are found
                throw new Exception("No messages found.");
            }


            if (lastmessage == null)
            {
                // Handle the case when no messages are found
                // You might want to log this or throw an exception based on your requirements
                throw new Exception("No messages found.");
            }


            var search = await _contactService.SearchContact(message.To);
            var contact = search.FirstOrDefault();
            if (contact == null)
            {

                contact = new Contact { FirstName = "unknown" };
                
                var phone = await _phoneService.AddNewPhone(new Phone { Numberphone = message.To });
                await _dataContext.SaveChangesAsync();


                contact.Phones.Add(phone.Last());
                var contactlist = await _dataContext.Contacts.AddAsync(contact);
                await _dataContext.SaveChangesAsync();
                
                var value = new Conversation { from = message.To, To = message.From, Contact = contact };
                value.Messages.Add(lastmessage);
                await _dataContext.Conversations.AddAsync(value);
                await _dataContext.SaveChangesAsync();
                var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.From).FirstOrDefaultAsync();

                team.Conversations.Add(value);
                _dataContext.Teams.Update(team);
                foreach (var message1 in value.Messages)
                {
                    if (message.To == value.from) { 
                        message1.IsRead = true;
                        _dataContext.Messages.Update(message1);
                    }
                }
                await _dataContext.SaveChangesAsync();
                
            }
            else
            {
                var conversation = await _dataContext.Conversations.FirstOrDefaultAsync(x => x.Contact.Id == contact.Id && x.To == message.From);

                if (conversation == null)
                {
                    var value = new Conversation { from = message.To, To = message.From, Contact = contact };

                    Message ms = lastmessage;
                    value.Messages.Add(ms);
                    await _dataContext.Conversations.AddAsync(value);
                    await _dataContext.SaveChangesAsync();
                    var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.From).FirstOrDefaultAsync();

                    team.Conversations.Add(value);
                    _dataContext.Teams.Update(team);
                    await _dataContext.SaveChangesAsync();
                    
                }
                else
                {
                    conversation.Messages.Add(lastmessage);

                    await _dataContext.SaveChangesAsync();
                    
                }
                foreach (var message1 in conversation?.Messages)
                {
                    if (message.To == conversation.from)
                    {
                        message1.IsRead = true;
                        _dataContext.Messages.Update(message1);
                    }
                }
                await _dataContext.SaveChangesAsync();

            }
            try
            {
                await _metaService.configWhat(message.From);
                TextMessageRequest textMessageRequest = new TextMessageRequest();
                textMessageRequest.To = message.To;
                textMessageRequest.Text = new WhatsAppText();
                textMessageRequest.Text.Body = message.Body;
                if (ContainsUrl(message.Body))
                    textMessageRequest.Text.PreviewUrl = true;
                textMessageRequest.Text.PreviewUrl = false;
                WhatsAppResponse gg = await _metaService._businessClient.SendTextMessageAsync(textMessageRequest);
                var idmessage = gg.Messages.FirstOrDefault().Id;
                lastmessage.IdContext = idmessage;
                _dataContext.Messages.Update(lastmessage);
                
                await _dataContext.SaveChangesAsync();
            }catch (WhatsappBusinessCloudAPIException ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return lastmessage;
        }

        public async Task<Message> AddMessageMediainConversationHub(MediaResponeForWtp mediaResponeForWtp)
        {
            _metaService.configWhat(mediaResponeForWtp.from);
            Message ms = new Message
            {
                From = mediaResponeForWtp.from,
                To = mediaResponeForWtp.to,
                MimeType = mediaResponeForWtp.mediatype,
                Caption = mediaResponeForWtp.Caption,
                IdMedia = mediaResponeForWtp.mediaid,
                fileid = mediaResponeForWtp.fileid,
                UserID=mediaResponeForWtp.UserId,
                Type = "file"
            };
            var respone = await addmessage(ms);
            try
            {
                int indexOfSlash = mediaResponeForWtp.mediatype.IndexOf('/');
                string resulti;
                // Check if the '/' character was found

                // Extract the substring from the start of the string to the '/' character
                resulti = mediaResponeForWtp.mediatype.Substring(0, indexOfSlash);

                // Output the result
                Console.WriteLine(resulti);
                switch (resulti)
                {
                    case "image":

                        MediaImage mediaImage = new MediaImage();
                        mediaImage.Id = mediaResponeForWtp.mediaid;
                        mediaImage.Caption = mediaResponeForWtp.Caption;
                        ImageMessageByIdRequest imageMessageByIdRequest = new ImageMessageByIdRequest();
                        imageMessageByIdRequest.Image = mediaImage;
                        imageMessageByIdRequest.To = mediaResponeForWtp.to;


                        var responeimage = await _metaService._businessClient.SendImageAttachmentMessageByIdAsync(imageMessageByIdRequest);
                        GC.Collect();
                        break;

                    case "video":

                        MediaVideo media = new MediaVideo();

                        media.Id = mediaResponeForWtp.mediaid;
                        media.Caption = mediaResponeForWtp.Caption;

                        VideoMessageByIdRequest videoMessageById = new VideoMessageByIdRequest();

                        videoMessageById.Video = media;

                        videoMessageById.To = mediaResponeForWtp.to;


                        var finalresult = await _metaService._businessClient.SendVideoAttachmentMessageByIdAsync(videoMessageById);

                        Console.WriteLine(finalresult.MessagingProduct);
                        break;

                    default:

                        MediaDocument mediadoc = new MediaDocument();

                        mediadoc.Id = mediaResponeForWtp.mediaid;
                        mediadoc.Caption = mediaResponeForWtp.Caption;

                        DocumentMessageByIdRequest documentMessageByIdRequest = new DocumentMessageByIdRequest();

                        documentMessageByIdRequest.Document = mediadoc;

                        documentMessageByIdRequest.To = mediaResponeForWtp.to;

                        var finalresultdoc = await _metaService._businessClient.SendDocumentAttachmentMessageByIdAsync(documentMessageByIdRequest);



                    break;

                }
                await _conversationhub.Clients.Group(ms.To).SendAsync("resive", ms);

                Console.WriteLine(ms.Id);
                return respone;
            }
            catch(Exception ex) 
            {
                throw new Exception(ex.Message);   
            }
        }

        public async Task<bool> Exist(string IdWhatsapp)
        {
            return await _dataContext.Conversations.Where(x=>x.To == IdWhatsapp).AnyAsync() ;
        }

        public async Task<Conversation> GetConversationByPhone(ConversationDTO conversation)
        {
            return await _dataContext.Conversations.FirstOrDefaultAsync(x => x.from == conversation.from && x.To == conversation.To);
        }

        public async Task<ConversationDTO> GetConversationDTO(string id)
        {
            var conv = await _dataContext.Conversations.FirstOrDefaultAsync(x => x.Id == int.Parse(id));
            return new ConversationDTO { Id = conv.Id, from = conv.from, To = conv.To };
        }

        public async Task<List<Conversation>> GetConversations(string IdWhatsapp)
        {

            try
            {
                return await _dataContext.Conversations
                    .AsNoTracking()
                    .Include(c => c.Contact)
                    .Include(c => c.Messages)
                    .Where(x => x.To == IdWhatsapp)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                //// Log the exception
                //_logger.LogError(ex, "Error fetching conversations for IdWhatsapp {IdWhatsapp}", IdWhatsapp);
                //throw; // Rethrow the exception for higher-level handling

                throw new Exception(ex.ToString());
            }



        }

        public async Task<Conversation> ResiveMessage(Message message)
        {
            await _dataContext.Messages.AddAsync(message);
            try
            {
                await _dataContext.SaveChangesAsync();
            }catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            var messages = await _dataContext.Messages.ToListAsync();
            Message lastmessage;
            if (messages.Any())
            {
                lastmessage = messages.Where(x => x.To == message.To).Last();

                // Rest of your code...

                if (lastmessage == null)
                {
                    // Handle the case when no messages are found
                    throw new Exception("No messages found.");
                }

                // Rest of your code...
            }
            else
            {
                // Handle the case when no messages are found
                throw new Exception("No messages found.");
            }






            if (lastmessage == null)
            {
                // Handle the case when no messages are found
                // You might want to log this or throw an exception based on your requirements
                throw new Exception("No messages found.");
            }


            var search = await _contactService.SearchContact(message.From);
            var contact = search.FirstOrDefault();
            if (contact == null)
            {

                contact = new Contact { FirstName = "unknown" };
                var phone = await _phoneService.AddNewPhone(new Phone { Numberphone = message.From });
                await _dataContext.SaveChangesAsync();


                contact.Phones.Add(phone.Last());
                var contactlist = await _dataContext.Contacts.AddAsync(contact);
                await _dataContext.SaveChangesAsync();
                contact = await _dataContext.Contacts
                .Where(c => c.Phones.Any(p => p.Numberphone == message.To))
                .FirstOrDefaultAsync();
                var value = new Conversation { from = message.From, To = message.To, Contact = contact };
                value.Messages.Add(lastmessage);
                await _dataContext.Conversations.AddAsync(value);
                await _dataContext.SaveChangesAsync();
                var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.To).FirstOrDefaultAsync();

                var result = await _dataContext.Conversations.OrderBy(x => x.Id).Include("Contact").Include("Messages").Where(x => x.Contact.Id == value.Contact.Id).LastAsync();
                team.Conversations.Add(result);
                _dataContext.Teams.Update(team);
                await _dataContext.SaveChangesAsync();
                //await _conversationhub.Clients.Group(lastmessage.To).SendAsync("resive", lastmessage);
                
            }
            else
            {
                var conversation = await _dataContext.Conversations.FirstOrDefaultAsync(x => x.Contact.Id == contact.Id && x.To == message.To);

                if (conversation == null)
                {
                    var value = new Conversation { from = message.From, To = message.To, Contact = contact };

                    Message ms = lastmessage;
                    value.Messages.Add(ms);
                    await _dataContext.Conversations.AddAsync(value);
                    await _dataContext.SaveChangesAsync();
                    var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.To).FirstOrDefaultAsync();

                    var result = await _dataContext.Conversations.OrderBy(x => x.Id).Include("Contact").Include("Messages").Where(x => x.Contact.Id == value.Contact.Id).LastAsync();
                    team.Conversations.Add(result);
                    _dataContext.Teams.Update(team);
                    await _dataContext.SaveChangesAsync();
                    //await _conversationhub.Clients.Group(lastmessage.To).SendAsync("resive", lastmessage);

                }
                else
                {
                    conversation.Messages.Add(lastmessage);

                    await _dataContext.SaveChangesAsync();
                    //await _conversationhub.Clients.Group(lastmessage.To).SendAsync("resive", lastmessage);

                }
                await _conversationhub.Clients.Group(conversation.Id.ToString()).SendAsync("resive", lastmessage);
                await _conversationhub.Clients.Group(conversation.To).SendAsync("resivelist", lastmessage);
            }
            
            return null;
        }

        public async Task<Conversation> UpdateConversation(ConversationDTO conversation)
        {
            var conv=await _dataContext.Conversations.Where(x=>x.Id== conversation.Id).FirstOrDefaultAsync();
            if (conv == null) return null;
            conv.from = conversation.from;
            conv.To = conversation.To;
            var listcontact=await _dataContext.Contacts.Where(x=>x.Id==conversation.ContactId).FirstOrDefaultAsync();
            conv.Contact = listcontact;
            _dataContext.Update(conv);
            await _dataContext.SaveChangesAsync();
            return await _dataContext.Conversations.FirstOrDefaultAsync(x => x.Id == conversation.Id);
        }



        public async Task<Message> addmessage(Message message)
        {
            if (string.IsNullOrEmpty(message.Caption))
            {
                message.Caption = " ";
            }
            

            await _dataContext.AddRangeAsync(message);
            try
            {
                await _dataContext.SaveChangesAsync();

            }catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            var messages = await _dataContext.Messages.ToListAsync();
            Message lastmessage;
            if (messages.Any())
            {
                lastmessage = messages.Where(x => x.To == message.To).Last();

                // Rest of your code...

                if (lastmessage == null)
                {
                    // Handle the case when no messages are found
                    throw new Exception("No messages found.");
                }

                // Rest of your code...
            }
            else
            {
                // Handle the case when no messages are found
                throw new Exception("No messages found.");
            }






            if (lastmessage == null)
            {
                // Handle the case when no messages are found
                // You might want to log this or throw an exception based on your requirements
                throw new Exception("No messages found.");
            }


            var search = await _contactService.SearchContact(message.To);
            var contact = search.FirstOrDefault();
            if (contact == null)
            {

                contact = new Contact { FirstName = "unknown" };
                var phone = await _phoneService.AddNewPhone(new Phone { Numberphone = message.To });
                await _dataContext.SaveChangesAsync();


                contact.Phones.Add(phone.Last());
                var contactlist = await _dataContext.Contacts.AddAsync(contact);
                await _dataContext.SaveChangesAsync();
                contact = await _dataContext.Contacts
                .Where(c => c.Phones.Any(p => p.Numberphone == message.To))
                .FirstOrDefaultAsync();
                var value = new Conversation { from = message.To, To = message.From, Contact = contact };
                value.Messages.Add(lastmessage);
                await _dataContext.Conversations.AddAsync(value);
                await _dataContext.SaveChangesAsync();
                var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.From).FirstOrDefaultAsync();

                var result = await _dataContext.Conversations.OrderBy(x => x.Id).Include("Contact").Include("Messages").Where(x => x.Contact.Id == value.Contact.Id).LastAsync();
                team.Conversations.Add(result);
                _dataContext.Teams.Update(team);
                await _dataContext.SaveChangesAsync();
                foreach (var message1 in value.Messages)
                {
                    if (message.To == value.from)
                    {
                        message1.IsRead = true;
                        _dataContext.Messages.Update(message1);
                    }
                }
                await _dataContext.SaveChangesAsync();
            }
            else
            {
                var conversation = await _dataContext.Conversations.FirstOrDefaultAsync(x => x.Contact.Id == contact.Id && x.To == message.From);

                if (conversation == null)
                {
                    var value = new Conversation { from = message.To, To = message.From, Contact = contact };

                    Message ms = lastmessage;
                    value.Messages.Add(ms);
                    await _dataContext.Conversations.AddAsync(value);
                    await _dataContext.SaveChangesAsync();
                    var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.From).FirstOrDefaultAsync();

                    var result = await _dataContext.Conversations.OrderBy(x => x.Id).Include("Contact").Include("Messages").Where(x => x.Contact.Id == value.Contact.Id).LastAsync();
                    team.Conversations.Add(result);
                    _dataContext.Teams.Update(team);
                    await _dataContext.SaveChangesAsync();
                    
                }
                else
                {
                    conversation.Messages.Add(lastmessage);

                    await _dataContext.SaveChangesAsync();
                    
                }
                foreach (var message1 in conversation.Messages)
                {
                    if (message.To == conversation.from)
                    {
                        message1.IsRead = true;
                        _dataContext.Messages.Update(message1);
                    }
                }
                await _dataContext.SaveChangesAsync();
            }
            return lastmessage;


        }



        public async Task<List<Message>> addRangeMessage(List<Message> messages)
        {
            await _metaService.configWhat(messages[0].From);


            foreach (var message in messages)
            {
                

                if (string.IsNullOrEmpty(message.Caption))
                {
                    message.Caption = " ";
                }
                Console.WriteLine(message.IdMedia);

                await _dataContext.AddAsync(message);


                Message lastmessage = message;
                






                if (lastmessage == null)
                {
                    // Handle the case when no messages are found
                    // You might want to log this or throw an exception based on your requirements
                    throw new Exception("No messages found.");
                }


                var search = await _contactService.SearchContact(message.To);
                var contact = search.FirstOrDefault();
                if (contact == null)
                {

                    contact = new Contact { FirstName = "unknown" };
                    var phone = await _phoneService.AddNewPhone(new Phone { Numberphone = message.To });
                    


                    contact.Phones.Add(phone.Last());
                    var contactlist = await _dataContext.Contacts.AddAsync(contact);
                    
                    contact = await _dataContext.Contacts
                    .Where(c => c.Phones.Any(p => p.Numberphone == message.To))
                    .FirstOrDefaultAsync();
                    var value = new Conversation { from = message.To, To = message.From, Contact = contact };
                    value.Messages.Add(lastmessage);
                    await _dataContext.Conversations.AddAsync(value);
                    
                    var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.From).FirstOrDefaultAsync();

                    var result = await _dataContext.Conversations.OrderBy(x => x.Id).Include("Contact").Include("Messages").Where(x => x.Contact.Id == value.Contact.Id).LastAsync();
                    team.Conversations.Add(result);
                    _dataContext.Teams.Update(team);
                    

                }
                else
                {
                    var conversation = await _dataContext.Conversations.FirstOrDefaultAsync(x => x.Contact.Id == contact.Id && x.To == message.From);

                    if (conversation == null)
                    {
                        var value = new Conversation { from = message.To, To = message.From, Contact = contact };

                        Message ms = lastmessage;
                        value.Messages.Add(ms);
                        await _dataContext.Conversations.AddAsync(value);
                        
                        var team = await _dataContext.Teams.Where(x => x.IDwhatsapp == message.From).FirstOrDefaultAsync();

                        var result = await _dataContext.Conversations.OrderBy(x => x.Id).Include("Contact").Include("Messages").Where(x => x.Contact.Id == value.Contact.Id).LastAsync();
                        team.Conversations.Add(result);
                        _dataContext.Teams.Update(team);
                        

                    }
                    else
                    {
                        conversation.Messages.Add(lastmessage);

                        

                    }
                }

                TextMessageRequest textMessageRequest = new TextMessageRequest();
                textMessageRequest.To = message.To;
                textMessageRequest.Text = new WhatsAppText();
                textMessageRequest.Text.Body = message.Body;
                textMessageRequest.Text.PreviewUrl = false;
                await _metaService._businessClient.SendTextMessageAsync(textMessageRequest);
               

            }

            try
            {
                 _dataContext.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            return messages;
        }

        public async Task<List<Message>> AddMessagesExcel(List<Contact> contacts, Message message)
        {
            var messages = new List<Message>();
            foreach(var contact in contacts)
            {

               var ms=new Message { From=message.From, To = contact.Phones[0].Numberphone,Body=message.Body,Type=message.Type,Timestamp=message.Timestamp,Caption=message.Caption,
                   MimeType=message.MimeType,fileid = message.fileid,IdMedia=message.IdMedia,Filename=message.Filename
               };
                await AddMessageinConversationHub(ms);
                
               
                
                messages.Add(ms);

            }
            return messages;
        }

        static bool ContainsUrl(string text)
        {
            // Regular expression pattern to match URLs
            string pattern = @"\b(?:https?|ftp):\/\/[-A-Za-z0-9+&@#\/%?=~_|!:,.;]*[-A-Za-z0-9+&@#\/%=~_|]";

            // Check if the text contains a URL
            return Regex.IsMatch(text, pattern);
        }
        
       public async Task<Message> updatestatuemessage(string id)
        {
            var ms=await _dataContext.Messages.FirstOrDefaultAsync(x=>x.IdContext == id);
            if(ms == null) return null;
            ms.IsRead = true;
            _dataContext.Messages.Update(ms);
            await _dataContext.SaveChangesAsync();
           await _conversationhub.Clients.Group(ms.To).SendAsync("update", ms);
            return ms;
        }

        public Task<Conversation> GetConversationById(int id)
        {
            var conv = _dataContext.Conversations.Include("Contact").Include("Messages").FirstOrDefaultAsync(x => x.Id == id);
            if (conv == null) return null;
            return conv;
        }
    }
}
