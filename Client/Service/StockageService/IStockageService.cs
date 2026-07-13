namespace WhatsappCloudApp.Client.Service.StockageService
{
    public interface IStockageService
    {
        Task<StockageData> GetStockageAsync();
    }
}
