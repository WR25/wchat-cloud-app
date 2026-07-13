using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using Radzen.Blazor;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.JWT;
using WhatsappCloudApp.Service.User_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.NewFolder
{
    public class TeamService : ITeamService
    {
        private readonly DataContext _dataContext;
        private readonly IUserService _userService;
        private readonly ReadCookies _readCookies;

        public TeamService(DataContext dataContext,IUserService userService,ReadCookies readCookies)
        {
            _dataContext = dataContext;
            _userService = userService;
            _readCookies = readCookies;
        }

        public async Task<List<Team>> AddTeam(TeamDTO team)
        {
            var value = new Team { 
                IDwhatsapp = team.IDwhatsapp,
                Name = team.Name,
                IdFolderDrive = team.IdFolderDrive,
                PhoneNumber=team.PhoneNumber,
                Description = team.Description
            };
            List<User> users = new List<User>();
            foreach (var c in team.UserID)
            {
                var user = await _dataContext.Users.FirstOrDefaultAsync(x => x.Id == c);
                if (user != null)
                {
                    users.Add(user);
                    user.Teams.Add(value); // Also add the team to the user's list of teams
                }
            }
            //value.ProjectManager = await _dataContext.Users.FirstOrDefaultAsync(x => x.Id == team.ProjectManagerID);
            value.Users = users;
            await _dataContext.Teams.AddAsync(value);


            ConvTeam convTeam = new ConvTeam { Name = value.Name, Users = value.Users };
            await _dataContext.ConvTeams.AddAsync(convTeam);

            await _dataContext.SaveChangesAsync();
            

            
            


            return await _dataContext.Teams
            .Select(t => new Team
                {
                Id = t.Id,
                // Copy the properties you need
                IDwhatsapp = t.IDwhatsapp,
                Name = t.Name,
                IdFolderDrive = t.IdFolderDrive,
                PhoneNumber = t.PhoneNumber,
                ProjectManager = t.ProjectManager,
                // Only include the Users, not their Teams
                Users = t.Users.Select(u => new User
                    {
                    // Copy the properties you need
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Password = u.Password,
                    Role = u.Role,

                        // etc.
                    }).ToList()
                }).ToListAsync();
        }

        public async Task<List<Team>> DeleteTeam(int id)
        {
            var value=await _dataContext.Teams.Include("Conversations").Include("Users").FirstOrDefaultAsync(gg=>gg.Id==id);
            if (value == null)
                return null;
            _dataContext.Teams.Remove(value);
            await _dataContext.SaveChangesAsync();
            return await _dataContext.Teams
            .Select(t => new Team
            {
                Id = t.Id,
                // Copy the properties you need
                IDwhatsapp = t.IDwhatsapp,
                Name = t.Name,
                IdFolderDrive = t.IdFolderDrive,
                // Only include the Users, not their Teams
                Users = t.Users.Select(u => new User
                {
                    // Copy the properties you need
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Password = u.Password,
                    Role = u.Role,

                    // etc.
                }).ToList()
            }).ToListAsync();
        }

        public async Task<Team> GetTeamById(int id)
        {
          
            
            var result=await _dataContext.Teams.Include("Users").Include("Contacts.Phones").FirstOrDefaultAsync(g=>g.Id==id);
            
            if (result == null )
                return null;

            result.Users = result.Users.Select(u => new User
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Password = u.Password,
                Role = u.Role
            }).ToList();
            result.Contacts = result.Contacts.Select(c => new Contact
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phones = c.Phones.Select(p => new Phone
                {
                    Id = p.Id,
                    Numberphone = p.Numberphone,
                    
                }).ToList()
            }).ToList();
            return result;
            
            
        }

        public async Task<string> GetTeamFolder(string whatsappid)
        {
           var result=await _dataContext.Teams.FirstOrDefaultAsync(x => x.IDwhatsapp == whatsappid);
            if (result == null)
                return null;
            return result.IdFolderDrive;
        }

        public async Task<List<Team>> GetTeams()
        {
            return await _dataContext.Teams
                .Select(t => new Team
                {
                    Id = t.Id,
                    IDwhatsapp = t.IDwhatsapp,
                    Name = t.Name,
                    IdFolderDrive = t.IdFolderDrive,
                    PhoneNumber = t.PhoneNumber,
                    Description = t.Description,
                    ProjectManager = t.ProjectManager,
                    Users = t.Users.Select(u => new User
                    {
                        Id = u.Id,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Email = u.Email,
                        Password = u.Password,
                        Role = u.Role
                    }).ToList(),
                    Conversations = t.Conversations.Select(c => new Conversation
                    {
                        Id = c.Id,
                        Messages = c.Messages.Select(m => new Message
                        {
                            Id = m.Id,
                            From = m.From,

                        }).ToList()
                    }).ToList()
                }).ToListAsync();
        }
        public async Task<List<Team>> GetTeamsUserIn(int id)
        {
            return await _dataContext.Users
    .Where(x => x.Id == id)
    .SelectMany(x => x.Teams)
    .Include(t => t.Users)
    .Select(t => new Team
    {
        Id = t.Id,
        IDwhatsapp = t.IDwhatsapp,
        Name = t.Name,
        IdFolderDrive = t.IdFolderDrive,
        PhoneNumber = t.PhoneNumber,
        Description = t.Description,
        Users = t.Users.Select(u => new User
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            Password = u.Password,
            Role = u.Role
        }).ToList(),
        Conversations = t.Conversations.Select(c => new Conversation
        {
            Id = c.Id,
            Messages = c.Messages.Select(m => new Message
            {
                Id = m.Id,
                From = m.From,

            }).ToList()
        }).ToList()
    }).ToListAsync();
            return await _dataContext.Teams.Where(x=>x.Users.Any(x=>x.Id==id)).Include("Conversations").Include("Users").ToListAsync();
        }
        // update team many to many

        public async Task<List<Team>> UpdateTeam(TeamDTO team)
        {
            try
            {
                var teamToUpdate = await _dataContext.Teams.Include(t => t.Users).FirstOrDefaultAsync(x => x.Id == team.Id);
                if (teamToUpdate == null)
                {
                    // Handle not found case
                    return null;
                }

                // Update the properties
                teamToUpdate.IDwhatsapp = team.IDwhatsapp;
                teamToUpdate.Name = team.Name;
                teamToUpdate.IdFolderDrive = team.IdFolderDrive;
                teamToUpdate.PhoneNumber = team.PhoneNumber;
                teamToUpdate.Description = team.Description;
                //teamToUpdate.ProjectManager = await _dataContext.Users.FirstOrDefaultAsync(x => x.Id == team.ProjectManagerID);
                
                // Clear the existing users
                teamToUpdate.Users.Clear();

                // Add the new users
                foreach (var userId in team.UserID)
                {
                    var user = await _dataContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
                    if (user != null)
                    {
                        teamToUpdate.Users.Add(user);
                    }
                }

                _dataContext.Teams.Update(teamToUpdate);


                if (await _dataContext.ConvTeams.FirstOrDefaultAsync(x => x.Name == teamToUpdate.Name)==null)
                {
                    // Handle not found case
                    var convTeam = new ConvTeam { Name = teamToUpdate.Name, Users = teamToUpdate.Users };
                    await _dataContext.ConvTeams.AddAsync(convTeam);
                }
                else
                {
                    var convTeam = await _dataContext.ConvTeams.Include("Users").FirstOrDefaultAsync(x => x.Name == teamToUpdate.Name);
                    if (convTeam != null)
                    {
                        convTeam.Users?.Clear();
                        
                    }
                    foreach (var userId in team.UserID)
                    {
                        var user = await _dataContext.Users.FirstOrDefaultAsync(x => x.Id == userId);
                        if (user != null)
                        {
                            convTeam.Users.Add(user);
                        }
                    }
                    _dataContext.ConvTeams.Update(convTeam);
                }
                await _dataContext.SaveChangesAsync();

                return await _dataContext.Teams.Select(t => new Team
                {
                    Id = t.Id,
                    IDwhatsapp = t.IDwhatsapp,
                    Name = t.Name,
                    IdFolderDrive = t.IdFolderDrive,
                    Users = t.Users.Select(u => new User
                    {
                        Id = u.Id,
                        FirstName = u.FirstName,
                        LastName = u.LastName,
                        Email = u.Email,
                        Password = u.Password,
                        Role = u.Role
                    }).ToList()
                }).ToListAsync();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }

        }

    }
}
