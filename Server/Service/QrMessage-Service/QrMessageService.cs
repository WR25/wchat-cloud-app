using Microsoft.EntityFrameworkCore;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Service.QrMessage_Service
{
    public class QrMessageService : IQrMessageService
    {
        private readonly DataContext _dataContext;
        private readonly IMetaService _metaService;

        public QrMessageService(DataContext dataContext,IMetaService metaService)
        {
            _dataContext = dataContext;
            _metaService = metaService;
        }
        public async Task<QRMessage> AddQrMessage(QRMessage qRMessage)
        {
           await _metaService.configWhat(qRMessage.WhatsappId);

            

            var respone = await _metaService._businessClient.CreateQRCodeMessageAsync(qRMessage.Message,"png");
            qRMessage.DeeplinkUrl = respone.DeepLinkUrl;
            qRMessage.ProfiledMessage = respone.PrefilledMessage;
            qRMessage.QrImmageUrl = respone.QrImageUrl;
            qRMessage.Code = respone.Code;
           await _dataContext.QRMessages.AddAsync(qRMessage);
            await _dataContext.SaveChangesAsync();
            return qRMessage;
        }

        public async Task<List<QRMessage>> GetListQrMessage()
        {
           var result = await _dataContext.QRMessages.ToListAsync();
            foreach(var item in result)
            {
                Console.WriteLine(item.Id);
            }
            return result;
        }

        public async Task RemoveQrMessage(int id)
        {
            var result=await _dataContext.QRMessages.FirstAsync(x=> x.Id == id);
            await _metaService.configWhat(result.WhatsappId);
            try
            {
                var c=await _metaService._businessClient.GetQRCodeMessageListAsync();
                
                foreach(var item in c.Data)
                {
                    Console.WriteLine(item.PrefilledMessage);
                    if (item.PrefilledMessage == result.ProfiledMessage)
                        await _metaService._businessClient.DeleteQRCodeMessageAsync(c.Data.IndexOf(item).ToString());

                }
               
                //_dataContext.QRMessages.Remove(result);
                //await _dataContext.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Console.Error.WriteLine(ex.ToString());
            }
           
            
            
        }
        
    }
}
