global using WhatsappBusiness.CloudApi;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Security.Claims;
using System.Text;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Extensions;
using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappCloudApp.Client.Service.AuthService;
using WhatsappCloudApp.Server;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.Ai_Services;
using WhatsappCloudApp.Server.Service.Appointment_Service;
using WhatsappCloudApp.Server.Service.BlockService;
using WhatsappCloudApp.Server.Service.ChatBot_Service;
using WhatsappCloudApp.Server.Service.Contact_Service;
using WhatsappCloudApp.Server.Service.Conversation_Service;
using WhatsappCloudApp.Server.Service.ExcelService;
using WhatsappCloudApp.Server.Service.Files_service;
using WhatsappCloudApp.Server.Service.GoogleSerivce;
using WhatsappCloudApp.Server.Service.HubService;
using WhatsappCloudApp.Server.Service.JWT;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Server.Service.NewFolder;
using WhatsappCloudApp.Server.Service.Phone_Service;
using WhatsappCloudApp.Server.Service.QrMessage_Service;
using WhatsappCloudApp.Server.Service.Template_Service;
using WhatsappCloudApp.Service.JWT;
using WhatsappCloudApp.Service.User_Service;
using ITemplateService = WhatsappCloudApp.Server.Service.Conversation_Service.ITemplateService;
using ITemplateService1 = WhatsappCloudApp.Server.Service.Template_Service.ITemplateService;
using TemplateService = WhatsappCloudApp.Server.Service.Conversation_Service.TemplateService;
using TemplateService1 = WhatsappCloudApp.Server.Service.Template_Service.TemplateService;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddDbContext<DataContext>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IJWTService, JWTService>();
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IConversationService, ConversationService>();
builder.Services.AddScoped<IPhoneService, PhoneService>();
builder.Services.AddScoped<IMessageService, MessageService>();
builder.Services.AddScoped<IFilesService,FilesService>();
builder.Services.AddScoped<IMetaService,MetaService>();
builder.Services.AddScoped<IExcelService, ExcelService>();
builder.Services.AddScoped<IBlockService, BlockService>();
builder.Services.AddScoped<ITemplateService, TemplateService>();
builder.Services.AddScoped<IQrMessageService, QrMessageService>();
builder.Services.AddScoped<ReadCookies>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddScoped<IGoogleService, GoogleService>();
builder.Services.AddScoped<ITemplateService1, TemplateService1>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IChatBotService, ChatBotService>();
builder.Services.AddScoped<IAIService, AIService>();
builder.Services.AddScoped<MyHub>();
builder.Configuration.AddJsonFile(
    "appsettings.local.json",
    optional: true,
    reloadOnChange: true);

var chatEndpoint = new Uri(builder.Configuration["AI:Ollama:Chat:Endpoint"] ?? "http://localhost:11434/");
var embeddingEndpoint = new Uri(builder.Configuration["AI:Ollama:Embedding:Endpoint"] ?? "http://localhost:11434/");
var chatModelId = builder.Configuration["AI:Ollama:Chat:ModelId"];
var embeddingModelId = builder.Configuration["AI:Ollama:Embedding:ModelId"];

builder.Services.AddChatClient(new OllamaChatClient(chatEndpoint, chatModelId));
builder.Services.AddEmbeddingGenerator(new OllamaEmbeddingGenerator(embeddingEndpoint, embeddingModelId));

//servicehub
builder.Services.AddScoped<ConversationHubwtp>();


//file

builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 512*1024*1024;
});

builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 512 * 1024 * 1024;
});


//WhatsappApi
builder.Services.Configure<WhatsAppBusinessCloudApiConfig>(options =>
{
    builder.Configuration.GetSection("WhatsAppBusinessCloudApiConfiguration").Bind(options);
});

WhatsAppBusinessCloudApiConfig whatsAppConfig = new WhatsAppBusinessCloudApiConfig();
whatsAppConfig.WhatsAppBusinessPhoneNumberId = builder.Configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["WhatsAppBusinessPhoneNumberId"];
whatsAppConfig.WhatsAppBusinessAccountId = builder.Configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["WhatsAppBusinessAccountId"];
whatsAppConfig.WhatsAppBusinessId = builder.Configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["WhatsAppBusinessId"];
whatsAppConfig.AccessToken = builder.Configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["AccessToken"];
whatsAppConfig.AppName = builder.Configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["AppName"];
whatsAppConfig.Version = builder.Configuration.GetSection("WhatsAppBusinessCloudApiConfiguration")["Version"];

builder.Services.AddWhatsAppBusinessCloudApiService(whatsAppConfig);
//Hub
builder.Services.AddSignalR(options =>
{
    options.ClientTimeoutInterval = TimeSpan.FromSeconds(60);
    options.HandshakeTimeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});



builder.Services.AddResponseCompression(options =>
options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(new[] { "application/octet-stream" }));

builder.Services.AddBlazoredLocalStorage();

//Swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey
    });

    options.OperationFilter<SecurityRequirementsOperationFilter>();
});
//cookies

builder.Services.AddAuthentication(
    x => {
        x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }
).AddJwtBearer(
    options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            ValidateAudience = false,
            ValidateIssuer = false,
            //RoleClaimType = ClaimTypes.Role, // Add this line
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("AppSettings:Token").Value!))
        };
    }
);
//file size 
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = long.MaxValue;
});


var app = builder.Build();

//cookies
app.UseCors("AllowAll");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

//gghost
app.UseDeveloperExceptionPage();



app.UseSwagger();
app.UseSwaggerUI();

app.UseResponseCompression();
app.UseHttpsRedirection();

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();




app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();




app.MapRazorPages();
app.MapControllers();
app.UseEndpoints(endpoints =>
{
    app.MapHub<HubGroupConversation>("/Group");
    
});
app.MapHub<MyHub>("/Notification");
app.MapHub<ConversationHubwtp>("/teamchathub");
app.MapHub<StatueConversationhub>("/statuehub");
//app.MapHub<HubGroupConversation>("/Group");
app.MapHub<NewSignalrConv>("/convteam");
app.MapFallbackToFile("index.html");

app.Run();
