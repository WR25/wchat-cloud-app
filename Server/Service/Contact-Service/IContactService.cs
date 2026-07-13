using WhatsappCloudApp.Shared;




namespace WhatsappCloudApp.Server.Service.Contact_Service
{
    public interface IContactService
    {
        Task<List<Contact>> GetAll();
        Task<List<Contact>> SearchContact(string query);
        Task<List<Contact>> AddContact(ContactDTO contact);
        Task<List<Contact>> DeleteContact(int id);
        Task<List<Contact>> UpdateContact(ContactDTO contact);
        Task<Contact> UpdateContactasContact(Contact contact);
        Task<Phone> AddNewPhone(Phone phone);
        Task<Contact>GetContact(int id);
    }
}

