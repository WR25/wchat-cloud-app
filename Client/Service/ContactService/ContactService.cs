
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Radzen;
using System.Net.Http.Json;
using WhatsappCloudApp.Client.Service.AuthService;
using WhatsappCloudApp.Client.Service.PhoneService;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Client.Service.ContactService
{
    public class ContactService : IContactService
    {
        private readonly HttpClient _httpClient;
        private readonly IPhoneService _service;
        private readonly ILocalStorageService localStorage;
        private readonly IAuthService authService;
        private readonly AuthenticationStateProvider authenticationStateProvider;
        private readonly NotificationService _notificationService;

        public ContactService(HttpClient httpClient,IPhoneService service,
            ILocalStorageService localStorage,IAuthService authService,
            AuthenticationStateProvider authenticationStateProvider,NotificationService notificationService)
        {
            
            _service = service;
            this.localStorage = localStorage;
            this.authService = authService;
            this.authenticationStateProvider = authenticationStateProvider;
            _notificationService = notificationService;
            _httpClient = httpClient;
        }
        public List<Contact> Contacts { get; set; } =new List<Contact>();

        public async Task<Contact> AddContact(Contact contact)
        {
            try
            {
                await _service.GetPhonesAsync();
                ContactDTO contactDTO = new ContactDTO { FirstName = contact.FirstName, LastName = contact.LastName, IdProject = contact.IdProject, Email = contact.Email, PhonesID = contact.Phones.Select(x => x.Id).ToList(), Teamid = contact.Teams.Select(t=>t.Id).ToList() };

                var http = await authService.GetHttpClient();
                var response = await http.PostAsJsonAsync("/api/Contact", contactDTO);
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    await authService.LogOut();
                    return null;
                }
                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    _notificationService.Notify(NotificationSeverity.Error, "Error", errorContent);
                    return null;
                }
                Contacts = await response.Content.ReadFromJsonAsync<List<Contact>>();
                return Contacts.LastOrDefault();
            }
            catch (System.Exception e)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", e.Message);
                Console.WriteLine(e.Message);
                return null;
            }
        }

        public async Task BlockContact(BlockDTO block)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync("/api/Phone/BlockContact", block);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                

            }
            if (!respone.IsSuccessStatusCode)
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());


        }

        public async Task DeleteContact(int id)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.DeleteAsync("/api/Contact/" + id);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                

            }
            if (!respone.IsSuccessStatusCode)
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
            Contacts = await respone.Content.ReadFromJsonAsync<List<Contact>>();

        }

        public async Task<Contact> GetContactByIdAsync(int id)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.GetAsync("/api/Contact/" + id);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
                return null;

            }
            if (!respone.IsSuccessStatusCode) { 
                _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
                return null;
            }
            return await respone.Content.ReadFromJsonAsync<Contact>();
        }

        public async Task GetContactsAsync()
        {
            var http = await authService.GetHttpClient();
            var respene = await http.GetAsync("/api/Contact");
            if (!respene.IsSuccessStatusCode)
                _notificationService.Notify(NotificationSeverity.Error, "Error", respene.RequestMessage.ToString());
            Contacts = await respene.Content.ReadFromJsonAsync<List<Contact>>();
        }

        public async Task<List<Contact>> SearchContact(string quary)
        {
            var http = await authService.GetHttpClient();
            var respone = await http.PostAsJsonAsync("/api/Contact/Search", quary);
            if (respone.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                ;

            }
            if (!respone.IsSuccessStatusCode)
            {
              _notificationService.Notify(NotificationSeverity.Error, "Error", respone.RequestMessage.ToString());
                return null;
            }
            var result = await respone.Content.ReadFromJsonAsync<List<Contact>>();
            if (result == null)
            {
                _notificationService.Notify(NotificationSeverity.Error, "Error", "No Contact Found");
                return null;
            }
            return result;
        }

        public async Task<Contact> UpdateContact(Contact contact)
        {
            await _service.GetPhonesAsync();
            ContactDTO contactDTO = new ContactDTO { Id = contact.Id ,FirstName=contact.FirstName,LastName=contact.LastName,IdProject=contact.IdProject,Email=contact.Email, Teamid = contact.Teams.Select(t => t.Id).ToList() };
            List<int> ids = new List<int>();
            foreach(var c in contact.Phones)
            {
                if(c.Id == null)
                {
                    _service.addPhonesAsync(c);
                    ids.Add( _service.Phones.Last().Id);
                }
                else
                {
                    ids.Add( c.Id );
                }
            }
            contactDTO.PhonesID = ids;
            var http = await authService.GetHttpClient();
            var respone = await http.PutAsJsonAsync("/api/Contact", contactDTO);
            if (respone.StatusCode==System.Net.HttpStatusCode.Unauthorized)
            {
                await authService.LogOut();
                return null;

            }
            if (!respone.IsSuccessStatusCode)
            {
                  var errorContent = await respone.Content.ReadAsStringAsync();
                   _notificationService.Notify(NotificationSeverity.Error, "Error", errorContent);
                return null;
            }
            Contacts =await respone.Content.ReadFromJsonAsync<List<Contact>>();
            return Contacts.FirstOrDefault(x => x.Id == contact.Id);
        }

        
    }

    }
