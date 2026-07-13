using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Phone_Service
{
    public class PhoneService : IPhoneService
    {
        private readonly DataContext _context;

        public PhoneService(DataContext context)
        {
            _context = context;
        }
        public async Task<List<Phone>> AddNewPhone(Phone phone)
        {
            await _context.Phones.AddAsync(phone);
            await _context.SaveChangesAsync();
            return await _context.Phones.ToListAsync();
        }

        public async Task<List<Phone>> AddRangePhones(List<Phone> phones)
        {
            var listresult = new List<Phone>();
            if(!_context.Phones.Where(x=>phones.Contains(x)).Any()) 
            {
                await _context.AddRangeAsync(phones);
                listresult.AddRange(_context.Phones.Where(x=>phones.Where(c=>c.Numberphone==x.Numberphone).Any()).ToList());
            }
            else
            {
                foreach(Phone phone in phones)
                {

                    if(!_context.Phones.Where(x => x.Id == phone.Id).Any())
                    {
                        await _context.Phones.AddAsync(phone);
                        listresult.Add(_context.Phones.Where(x => phones.Where(c => c.Numberphone == x.Numberphone).Any()).FirstOrDefault());
                    }
                    else
                    {
                        listresult.Add(phone);
                    }
                }
            }
            await _context.SaveChangesAsync();
            return listresult;
            
            
        }

        public async Task<bool> BlockContact(BlockDTO blockDTO)
        {
            var contact=await _context.Contacts.Include("Phones").FirstOrDefaultAsync();
            if (contact == null)
            {
                return false;
            }
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == blockDTO.UserId);
            var listBlack=new List<Block>();
            foreach(Phone c in contact.Phones)
            {
                var x = new Block { PhoneNumber = c.Numberphone, Excuse = blockDTO.Excuse, User = user };
                listBlack.Add(x);

            }
            await _context.Blocks.AddRangeAsync(listBlack);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> BlockPhone(BlockDTO blockDTO)
        {
            var block=new Block { PhoneNumber = blockDTO.PhoneNumber ,Excuse=blockDTO.Excuse};
            var result = await _context.Users.FirstOrDefaultAsync(x => x.Id == blockDTO.UserId);
            if(result == null)
            {
                return false;
            }
            block.User = result;
            await _context.Blocks.AddAsync(block);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Phone>> DeletePhone(int id)
        {
            var phone = await _context.Phones.FirstOrDefaultAsync(x => x.Id == id);
            if (phone == null)
                return null;
            _context.Phones.Remove(phone);
            await _context.SaveChangesAsync();
            return await _context.Phones.ToListAsync();
            
        }

        public async Task<List<Phone>> GetAllPhones()
        {
            return await _context.Phones.ToListAsync();
        }

        public async Task<List<Phone>> UpdatePhone(Phone phone)
        {
            var result=await _context.Phones.FirstOrDefaultAsync(x=>x.Id==phone.Id);
            if (result == null)
                return null;
            result.Numberphone= phone.Numberphone;
             _context.Phones.Update(result);
            await   _context.SaveChangesAsync();
            return await _context.Phones.ToListAsync();
        }
    }
}
