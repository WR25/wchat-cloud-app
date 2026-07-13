namespace WhatsappCloudApp.Client.Service.PhoneService
{
    public interface IPhoneService
    {
        public List<Phone> Phones { get; set; }
        Task GetPhonesAsync();
        Task addPhonesAsync(Phone phone);
        Task UpdatePhone(Phone phone);
        Task DeletePhoneAsync(Phone phone);
        Task<bool> BlockPhone(BlockDTO block);
        Task<List<Phone>> AddRangePhone(List<Phone> phoneList);
        

    }
}
