using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Contact_Service
{
    public class ContactService : IContactService
    {
        private readonly DataContext _dataContext;
        
        public ContactService(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public async Task<List<Contact>> AddContact(ContactDTO contact)
        {
            var value=new Contact { FirstName=contact.FirstName, LastName=contact.LastName, Email=contact.Email ,IdProject=contact.IdProject};
            foreach(int c in contact.PhonesID)
            {
                var result=await _dataContext.Phones.FirstOrDefaultAsync(x => x.Id == c);
                if (result != null)
                {
                    value.Phones.Add(result);
                }
                    
            }
            _dataContext.Contacts.Add(value);
            await _dataContext.SaveChangesAsync();
            foreach (int c in contact.Teamid)
            {
                var resultteam = await _dataContext.Teams.Include("Contacts").FirstOrDefaultAsync(x => x.Id ==c);
                if (resultteam != null)
                {
                    value.Teams.Add(resultteam);
                    resultteam.Contacts.Add(value);
                    _dataContext.Contacts.Update(value);
                    _dataContext.Teams.Update(resultteam);

                }
                else
                {
                    _dataContext.Contacts.Update(value);
                }

            }
          

            

            await _dataContext.SaveChangesAsync();
            
            return await _dataContext.Contacts.Include("Phones").ToListAsync(); 
            
        }

        public async Task<Phone> AddNewPhone(Phone phone)
        {
            await _dataContext.AddAsync(phone);
            await _dataContext.SaveChangesAsync();
            var result=await _dataContext.Phones.FirstOrDefaultAsync(xxx => xxx.Numberphone == phone.Numberphone);
            return result;
        }

        public async Task<List<Contact>> DeleteContact(int id)
        {
            var result = await _dataContext.Contacts.Include("Phones").FirstOrDefaultAsync(xxx => xxx.Id == id);
            if (result == null)
                return null;

            // Remove the contact from the associated conversations
            var conversations = await _dataContext.Conversations.Include("Messages").Where(c => c.Contact==result).ToListAsync();
            foreach (var conversation in conversations)
            {
                _dataContext.Remove(conversation);
            }

            _dataContext.Contacts.Remove(result);
            await _dataContext.SaveChangesAsync();
            return await _dataContext.Contacts.Include("Phones").ToListAsync();
        }

        public async Task<List<Contact>> GetAll()
        {
            var contacts = await _dataContext.Contacts
                .Include(c => c.Phones)
                .Include(c => c.Teams)
                .ToListAsync();

            // Map Teams to TeamDTOs
            foreach (var contact in contacts)
            {
                contact.Teams = contact.Teams.Select(t => new Team { Id = t.Id, Name = t.Name, IDwhatsapp = t.IDwhatsapp, IdFolderDrive = t.IdFolderDrive }).ToList();
            }

            return contacts;
        }

        public async Task<Contact> GetContact(int id)
        {
            return await _dataContext.Contacts.Include("Phones").FirstOrDefaultAsync(x=>x.Id==id);
            
        }

        public Task<List<Contact>> SearchContact(string query)
        {
            var searchResults = _dataContext.Contacts.Include("Phones")
        .Where(contact =>
            contact.FirstName.Contains(query) ||
            contact.LastName.Contains(query) ||
            contact.Email.Contains(query) ||contact.Phones.Any(x=>x.Numberphone.Contains(query))
            )
        .ToList();

            return Task.FromResult(searchResults);
        }
        
        public async Task<List<Contact>> UpdateContact(ContactDTO contact)
        {
            if( _dataContext.Contacts.Any(x => x.Id == contact.Id))
            {
                var value = new Contact {Id=contact.Id, FirstName = contact.FirstName, LastName = contact.LastName, Email = contact.Email, IdProject = contact.IdProject };
                var list = new List<Phone>();
                foreach (int c in contact.PhonesID)
                {
                    list.Add( _dataContext.Phones.FirstOrDefault(x => x.Id == c));

                }
                value.Phones=list;
                _dataContext.Contacts.Update(value);
                foreach (int c in contact.Teamid)
                {
                    var resultteam = await _dataContext.Teams.Include("Contacts").FirstOrDefaultAsync(x => x.Id == c);
                    if (resultteam != null)
                    {
                        value.Teams.Add(resultteam);
                        resultteam.Contacts.Add(value);
                        _dataContext.Contacts.Update(value);
                        _dataContext.Teams.Update(resultteam);

                    }
                    else
                    {
                        _dataContext.Contacts.Update(value);
                    }

                }
                
                await _dataContext.SaveChangesAsync();
                return await _dataContext.Contacts.Include("Phones").ToListAsync();
            }
            return null;
        }

        public async Task<Contact> UpdateContactasContact(Contact contact)
        {
             _dataContext.Contacts.Update(contact);
            await _dataContext.SaveChangesAsync();
            return contact;
        }
    }
}
