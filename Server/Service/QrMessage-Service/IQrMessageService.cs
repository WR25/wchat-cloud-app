using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.QrMessage_Service
{
    public interface IQrMessageService
    {
        Task<List<QRMessage>> GetListQrMessage();
        Task<QRMessage> AddQrMessage(QRMessage qRMessage);
        Task RemoveQrMessage(int id );

    }
}
