using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.BlockService
{
    public class BlockService : IBlockService
    {
        private readonly DataContext _dataContext;

        public BlockService(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public async Task blockNumber(BlockDTO number)
        {
            await _dataContext.Blocks.AddAsync(new Block() { PhoneNumber = number.PhoneNumber,User=await _dataContext.Users.FirstAsync(x=>x.Id==number.UserId),
            Excuse=number.Excuse});
           await _dataContext.SaveChangesAsync();
        }

        public async Task DeBLockNumber(string number)
        {
            var c = await _dataContext.Blocks.Where(x => x.PhoneNumber == number).FirstAsync();
            _dataContext.Blocks.Remove(c);
            await _dataContext.SaveChangesAsync();
        }

        public async Task<List<Block>> GetAllPhonesBlocked()
        {
           return await _dataContext.Blocks.Include("User").ToListAsync();
        }

        public async Task<bool> IsNumberBlocked(string number)
        {
            return await _dataContext.Blocks.Where(x=>x.PhoneNumber == number).AnyAsync();
        }
    }
}
