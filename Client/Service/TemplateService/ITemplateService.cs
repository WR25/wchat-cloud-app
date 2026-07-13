namespace WhatsappCloudApp.Client.Service.TemplateService
{
    public interface ITemplateService
    {
        public List<TemplateMessage> TemplateMessages { get; set; }
        public Task GetTemplateMessages();
        public Task AddTemplate(TemplateMessage templateMessage);
        public Task UpdateTemplate(TemplateMessage templateMessage);
        public Task DeleteTemplate(int templateId);
        public Task<TemplateMessage> GetTemplateWhiteTag(string tag);
    }
}
