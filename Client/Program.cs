global using WhatsappCloudApp.Shared;
global using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Radzen;
using System.Net.NetworkInformation;
using WhatsappCloudApp.Client;
using WhatsappCloudApp.Client.Service.ContactService;
using WhatsappCloudApp.Client.Service.ConversationService;
using WhatsappCloudApp.Client.Service.LoginService;
using WhatsappCloudApp.Client.Service.PhoneService;
using WhatsappCloudApp.Client.Service.TeamService;
using WhatsappCloudApp.Client.Service.UserService;
using BlazorDownloadFile;
using WhatsappCloudApp.Client.Service.UploadFile;
using WhatsappCloudApp.Client.Service.AuthService;
using WhatsappCloudApp.Client.Service.TemplateService;
using WhatsappCloudApp.Client.Service.BlockService;
using WhatsappCloudApp.Client.Service.QRMessageService;
using Microsoft.AspNetCore.SignalR;
using WhatsappCloudApp.Client.Service.SignalRService;
using WhatsappCloudApp.Client.Pages.Conversation;
using WhatsappCloudApp.Client.Service.ConvTeamService;
using WhatsappCloudApp.Client.Service.AppointmentService;
using WhatsappCloudApp.Client.Service.StockageService;
using WhatsappCloudApp.Client.Service.CHatBotService;
using WhatsappCloudApp.Client.Service.ProfileService;




var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Add services for authentication
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();
builder.Services.AddAuthorizationCore();

builder.Logging.AddFilter("Microsoft.AspNetCore.Authorization.*", LogLevel.None);

builder.Services.AddBlazoredLocalStorage();

//blazoedownloadfile
builder.Services.AddBlazorDownloadFile(ServiceLifetime.Scoped);

//cookies
//builder.Services.AddTransient<JwtBearerTokenHandler>();
//builder.Services.AddHttpClient("ServerAPI", client => client.BaseAddress = new Uri("https://your-api-url"))
//    .AddHttpMessageHandler<JwtBearerTokenHandler>();

//Service
builder.Services.AddScoped<ILoginServices, LoginServices>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITeamService,TeamService>();
builder.Services.AddScoped<IPhoneService, PhoneService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IConversationService, ConversationService>();
builder.Services.AddScoped<IServiceFileUploadAndDownload, ServiceFileUploadAndDownload>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITemplateService, TemplateService>();
builder.Services.AddScoped<IBlockService, BlockService>();
builder.Services.AddScoped<IQRMessageService, QRMessageService>();
builder.Services.AddScoped<ISignalRService, SignalRService>();
builder.Services.AddScoped<SharedStateService>();
builder.Services.AddScoped<IConvTeamService, ConvTeamService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IStockageService, StockageService>();
builder.Services.AddScoped<ICHatBotService,ChatBotService>();
builder.Services.AddScoped<IProfileService,ProfileService>();


//radzen
builder.Services.AddRadzenComponents();

await builder.Build().RunAsync();
