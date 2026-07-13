namespace WhatsappCloudApp.Client.Service.ContactService
{
    public interface IContactService
    {
        public List<Contact> Contacts { get; set; }
        
        Task GetContactsAsync();
        Task<Contact> GetContactByIdAsync(int id);
        Task<List<Contact>> SearchContact(string quary);
        Task<Contact> AddContact(Contact contact);
        Task DeleteContact(int id);
        Task<Contact> UpdateContact(Contact contact);
        Task BlockContact(BlockDTO block);
    }
}
