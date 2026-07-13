namespace WhatsappCloudApp.Client.Service.QRMessageService
{
    public interface IQRMessageService
    {
        public List<QRMessage> qRMessages { get; set; }

        Task AddqRMessage(QRMessage qRMessage);
        Task DelateQrMessage(int ind);
        Task GetQrMessages();
    }
}
