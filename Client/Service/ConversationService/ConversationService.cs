
using System.Net.Http;
using System.Net.Http.Json;
using Newtonsoft.Json;
using Radzen;
using WhatsappCloudApp.Client.Service.AuthService;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Client.Service.ConversationService
{
    public class ConversationService : IConversationService
    {
        private readonly HttpClient _httpClient;
        private readonly IAuthService authService;
        private readonly NotificationService _notificationService;

        public ConversationService(HttpClient httpClient,IAuthService authService,NotificationService notificationService)
        {
            
            this.authService = authService;
            _notificationService = notificationService;
            _httpClient = httpClient;
        }
        public List<Conversation> Conversations { get; set ; }= new List<Conversation>();

        public async Task<Conversation> addMessage(Message message)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync("/api/Conversation", message);
            if(respone.StatusCode== System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
                
            }
            var result=await respone.Content.ReadFromJsonAsync<Conversation>();
            
               //await GetConversations(message.To);   
            
            return result;
        }

        public async Task GetConversations(string idwhatsapp)
        {
            var http = await authService.GetHttpClient();
            var response = await http.GetAsync("/api/Conversation/" + idwhatsapp);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (response.Content.Headers.ContentType.MediaType == "application/json")
            {
                var result = response.Content.ReadAsStringAsync().Result;
                Conversations= JsonConvert.DeserializeObject<List<Conversation>>(result);
            }    
            //if (!response.IsSuccessStatusCode)
            //{
            //    throw new Exception("No conversation found with that WhatsApp ID.");
            //}

            //// Log the raw JSON response


            //// Attempt to deserialize JSON
            //Conversations = await response.Content.ReadFromJsonAsync<List<Conversation>>();
        }

        public async Task<Conversation> GetConversation(ConversationDTO conversation)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync("/api/Conversation", conversation);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                    
            }
            return null;
        }

        public async Task UpdateConversation(ConversationDTO conversation)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PutAsJsonAsync("/api/Conversation", conversation);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                return;
            }
            if (!respone.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
                return;
            }
            var result = await respone.Content.ReadFromJsonAsync<Conversation>();
            if (!Conversations.Any(x => x.Id == result.Id))
            {
                Conversations.Add(result);
            }
            else
            {
                var index = Conversations.FindIndex(x => x.Id == result.Id);
                Conversations[index] = result;
            }
            

        }


        public async Task<Conversation> UploadFile(MyEntityWithFile myEntityWithFile)
        {
            try
            {
                // Post the data to the API endpoint
                var http = await authService.GetHttpClient();
                var response = await http.PostAsJsonAsync<MyEntityWithFile>("api/YourController/upload", myEntityWithFile);
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await authService.LogOut();
                    
                }
                // Handle the response as needed
                if (response.IsSuccessStatusCode)
                {
                    
                    
                    var result = await response.Content.ReadFromJsonAsync<Conversation>();

                    //await GetConversations(message.To);   

                    return result;
                }
                else
                {
                    _notificationService.Notify(NotificationSeverity.Error, "Error", response.RequestMessage.ToString());
                    return null;
                }
            }
            catch (Exception ex)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", ex.Message);
                return null;
            }
        }

        public Task downloadfile(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Conversation> SendVoiceMessage(VoiceMessage message)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync("/api/Conversation/voicemessage", message);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                
            }
            if (!respone.IsSuccessStatusCode)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
                

            }
            var result = await respone.Content.ReadFromJsonAsync<Conversation>();

            //await GetConversations(message.To);   

            return result;
        }

        public async Task<Conversation> Sendmediatowtp(MediaResponeForWtp mediaResponeForWtp)
        {
            try
            {
                var http = await authService.GetHttpClient();
                var response = await http.PostAsJsonAsync("/api/Conversation/sendFile", mediaResponeForWtp);
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await authService.LogOut();
                    
                }

                if (!response.IsSuccessStatusCode)
                {
                    var errorMessage = $"Error sending media file. Status code: {response.StatusCode}. Reason: {response.ReasonPhrase}.";
                    // Log the error message

                    Console.WriteLine(errorMessage);
                    // You can throw a more specific exception if desired
                    throw new HttpRequestException(errorMessage);
                }

                // If the request is successful, deserialize the response if necessary
                // For example, if the server returns a JSON response, you can deserialize it here
                // var result = await response.Content.ReadAsAsync<YourResponseType>();
                // return result;

                // For now, return null
                return null;
            }
            catch (HttpRequestException ex)
            {
                // Log the exception
               Console.WriteLine(ex.Message);
                // Rethrow the exception to propagate it to the caller
                throw;
            }
            catch (Exception ex)
            {
                // Log any other unexpected exceptions
                Console.WriteLine(ex.Message);
                // Rethrow the exception to propagate it to the caller
                throw;
            }
        }


    }
}
