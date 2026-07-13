using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.BlockService
{
    public interface IBlockService
    {
        Task<bool> IsNumberBlocked(string number);
        Task<List<Block>> GetAllPhonesBlocked();
        Task blockNumber(BlockDTO number);
        Task DeBLockNumber(string number);
    }
}
