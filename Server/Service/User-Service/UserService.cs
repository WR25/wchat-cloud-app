using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Service.JWT;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Service.User_Service
{
    public class UserService : IUserService
    {
        private readonly IJWTService _jWTService;
        private readonly DataContext _dataContext;

        public UserService(IJWTService jWTService, DataContext dataContext)
        {
            _jWTService = jWTService;
            _dataContext = dataContext;
        }



        public async Task<List<User>?> AddUser(User user)
        {
            var result = await _dataContext.Users.FirstOrDefaultAsync(x => x.Email == user.Email);

            if (result != null)
            {
                return null;
            }
            string password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            user.Password = password;
            _dataContext.Users.Add(user);
            _dataContext.SaveChanges();
            var list = await _dataContext.Users.ToListAsync();

            return list;
        }

        public async Task<List<User>?> DeletUser(int id)
        {
            var result = await _dataContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (result == null)
            {
                return null;
            }
            _dataContext.Users.Remove(result);
            _dataContext.SaveChanges();
            var list = await _dataContext.Users.ToListAsync();
            return list;


        }

        public async Task<User?> GetUser(int id)
        {
            var result = await _dataContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (result == null)
                return null;
            return result;
        }

        public async Task<List<User>> GetUsers()
        {
            var result = await _dataContext.Users.Select(u=> new User
            {
                Id = u.Id,
                Email = u.Email,
                Role = u.Role,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Teams = u.Teams.Select(t=>new Team { Id=t.Id,Name=t.Name,IDwhatsapp=t.IDwhatsapp}).ToList(),
            }).ToListAsync();
            
            return result;

        }

        public async Task<List<User>?> UpdatUser(User user)
        {
            
            
            var result =  _dataContext.Users.Where(x => x.Id == user.Id);
            if (result == null)
            {
                return null;
            }
            _dataContext.Users.Update(user);
            _dataContext.SaveChanges();
            return await _dataContext.Users.ToListAsync();

        }
        public async Task<User> RegisterUser(User user)
        {


            await _dataContext.Users.AddAsync(user);
            _dataContext.SaveChanges();

            return await _dataContext.Users.FindAsync(user.Id);
        }
        public async Task<User?> LoginUser(string email, string password)
        {


            var user = await _dataContext.Users.Include("AdressIPs").FirstOrDefaultAsync(x => x.Email == email);
            if (!BCrypt.Net.BCrypt.Verify(password, user?.Password))
                return null;
            return user;
        }
        
        public async Task<bool> findemail(string email)
        {
            var result = await _dataContext.Users.ToListAsync();
            var user = result.FirstOrDefault(x => x.Email == email);
            if (user == null)
            {
                return false;
            }
            return true;
        }

        public async Task<User> GetProfile(int id)
        {
            
            var result = await _dataContext.Users.Select(U => new User
            {
                FirstName = U.FirstName,
                LastName = U.LastName,
                Id = U.Id,
                Email = U.Email,
                Role = U.Role,
                Phone = U.Phone,
                Password = U.Password,
                Teams = U.Teams.Select(t => new Team { Id = t.Id, Name = t.Name, IDwhatsapp = t.IDwhatsapp }).ToList(),
                AdressIPs = U.AdressIPs.ToList()
            }).FirstOrDefaultAsync(x => x.Id == id);
            if (result == null)
                return null;
           
            
            return result;
        }

        public async Task<User> UpdateProfile(User user)
        {
           
            
            var existingUser = await _dataContext.Users
                .Include(u => u.AdressIPs)
                .FirstOrDefaultAsync(u => u.Id == user.Id);

           
            if (existingUser == null)
            {
                return null;
            }
            user.Role =existingUser.Role;
            
            _dataContext.Entry(existingUser).CurrentValues.SetValues(user);

           
            foreach (var existingAdressIP in existingUser.AdressIPs.ToList())
            {
                if (!user.AdressIPs.Any(a => a.id == existingAdressIP.id))
                {
                    _dataContext.Remove(existingAdressIP);
                }
            }

            
            foreach (var newAdressIP in user.AdressIPs)
            {
                var existingAdressIP = existingUser.AdressIPs
                    .FirstOrDefault(a => a.id == newAdressIP.id);

                if (existingAdressIP != null)
                {
                    
                    _dataContext.Entry(existingAdressIP).CurrentValues.SetValues(newAdressIP);
                }
                else
                {
                    
                    existingUser.AdressIPs.Add(newAdressIP);
                }
            }

            
            await _dataContext.SaveChangesAsync();

            return existingUser;
        }
    }
}
