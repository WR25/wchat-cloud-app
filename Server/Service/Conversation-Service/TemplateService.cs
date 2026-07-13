using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.Conversation_Service
{
    public class TemplateService : ITemplateService
    {
        private readonly DataContext _dataContext;

        public TemplateService(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        public async Task<TemplateMessage> CreateAsync(TemplateMessage templateMessage)
        {
            await _dataContext.Messages.AddAsync(templateMessage.Message);
            await _dataContext.templateMessages.AddAsync(templateMessage);
            await _dataContext.SaveChangesAsync();
            return templateMessage;
        }

        public async Task DeleteAsync(int id)
        {
            var respone=await _dataContext.templateMessages.Where(x=>x.Id==id).FirstAsync();
            _dataContext.templateMessages.Remove(respone);
            await _dataContext.SaveChangesAsync();
        }

        public async Task<List<TemplateMessage>> GetAll()
        {
            return await _dataContext.templateMessages.Include("Message").ToListAsync();
        }

        public async Task<TemplateMessage> GetTemplateWhiteTage(string tags)
        {
            var result=await _dataContext.templateMessages.Where(x=>x.Tag==tags).FirstAsync();
            return result;
        }

        

        public async Task<TemplateMessage> UpdateAsync(TemplateMessage templateMessage)
        {
             _dataContext.templateMessages.Update(templateMessage);
            await _dataContext.SaveChangesAsync();
            return templateMessage;
        }
    }
}
