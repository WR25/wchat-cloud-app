
using Microsoft.Extensions.AI;
using Azure;
using Azure.AI.Inference;

namespace WhatsappCloudApp.Server.Service.Ai_Services
{
    public class AIService : IAIService
    {
        private readonly IConfiguration _configuration;

        public AIService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string GetResponse(string message)
        {

            var endpoint = new Uri("https://models.inference.ai.azure.com");
            var token = _configuration["AI:GitHubModels:Token"]
                ?? throw new InvalidOperationException("AI:GitHubModels:Token is not configured. Set it in appsettings.local.json.");
            var credential = new AzureKeyCredential(token);
            var model = "DeepSeek-V3";

            var client = new ChatCompletionsClient(
                endpoint,
                credential,
                new AzureAIInferenceClientOptions());

            
            
                
                var requestOptions = new ChatCompletionsOptions()
                {
                    Messages =
    {
        new ChatRequestUserMessage(message),
new ChatRequestSystemMessage("You are an assistant that talks like a normal person, having a simple daily conversation like a friend."),
},
                    MaxTokens = 1000,
                    Model = model

                };

                Response<ChatCompletions> response = client.Complete(requestOptions);
                System.Console.WriteLine(response.Value.Content);

            return response.Value.Content;
        }
    }
}
