using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.ExcelService
{
    public interface IExcelService
    {
        Task<List<Contact>> AddExcelContact(List<Contact> contacts,int id);
        Task<List<Contact>> FoundContacts(List<Contact> contacts);
    }
}
