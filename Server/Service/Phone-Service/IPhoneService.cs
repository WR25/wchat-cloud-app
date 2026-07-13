using System.Dynamic;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Phone_Service
{
    public interface IPhoneService
    {
        Task<List<Phone>> AddNewPhone(Phone phone);
        Task<List<Phone>> UpdatePhone(Phone phone);
        Task<List<Phone>> DeletePhone(int id);
        Task<bool> BlockPhone(BlockDTO blockDTO );
        Task<bool> BlockContact(BlockDTO blockDTO);
        Task<List<Phone>> GetAllPhones();
        Task<List<Phone>> AddRangePhones(List<Phone> phones);
        

    }
}
