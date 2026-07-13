
namespace WhatsappCloudApp.Server.Service.ExcelService
{
    using Microsoft.EntityFrameworkCore;
    using OfficeOpenXml;
    using WhatsappCloudApp.Server.Data;
    using WhatsappCloudApp.Shared;
    using System.IO;
    using System.Threading.Tasks;
	using WhatsappCloudApp.Server.Service.Contact_Service;

	public class ExcelService : IExcelService
    {
        private readonly DataContext _dataContext;
		private readonly IContactService _contactService;

		public ExcelService(DataContext dataContext,IContactService contactService)
        {
            _dataContext = dataContext;
			_contactService = contactService;
		}

        public async Task<List<Contact>> AddExcelContact(List<Contact> contacts,int id)
        {
           
           await _dataContext.Contacts.AddRangeAsync(contacts);
            var team = await _dataContext.Teams.Include("Contacts").FirstOrDefaultAsync(x => x.Id == id);
            team.Contacts.AddRange(contacts);
            Console.WriteLine("team.Contacts.Count: " + team.Contacts.Count);
            _dataContext.Teams.Update(team);
            await _dataContext.SaveChangesAsync();
            return contacts;
            
        }

        public async Task<List<Contact>> FoundContacts(List<Contact> contacts)
        {
            List<Contact> updatedContacts = new List<Contact>();

            foreach (var contact in contacts)
            {
                Contact updatedContact = contact;

                if (!string.IsNullOrEmpty(contact.Phones[0].Numberphone))
                {
                    var c = await _contactService.SearchContact(contact.Phones[0].Numberphone);
                    updatedContact = c.FirstOrDefault() ?? contact;
                }
                else if (!string.IsNullOrEmpty(contact.IdProject))
                {
                    var c = await _contactService.SearchContact(contact.IdProject);
                    updatedContact = c.FirstOrDefault() ?? contact;
                }
                else if (contact.Id != null)
                {
                    var c = await _contactService.GetContact(contact.Id);
                    updatedContact = c ?? contact;
                }

                updatedContacts.Add(updatedContact);
            }

            return updatedContacts;
        }

    }

}
