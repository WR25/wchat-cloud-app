using Newtonsoft.Json;
using WhatsappCloudApp.Client.Service.AuthService;

namespace WhatsappCloudApp.Client.Service.StockageService
{
    public class StockageService : IStockageService
    {
        private readonly IAuthService authService;

        public StockageService(IAuthService authService)
        {
            this.authService = authService;
        }

        public async Task<StockageData> GetStockageAsync()
        {
            var http = await authService.GetHttpClient();
            var response = await http.GetAsync("api/stockage");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                // Parse the JSON response
                var stockageData = JsonConvert.DeserializeObject<StockageData>(content);
                return stockageData;
            }
            else
            {
                return null;
            }
        }
    }

    public class StockageData
    {
        public double AvailableSpace { get; set; }
        public double TotalSpace { get; set; }
    }
}
