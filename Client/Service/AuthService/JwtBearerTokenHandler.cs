using System.Net.Http.Headers;

namespace WhatsappCloudApp.Client.Service.AuthService
{
    public class JwtBearerTokenHandler : DelegatingHandler
    {
        private readonly IAuthService _authService;

        public JwtBearerTokenHandler(IAuthService authService)
        {
            _authService = authService;
        }

        //protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        //{
        //   //// var token = await _authService.GetToken();
        //   // if (!string.IsNullOrEmpty(token))
        //   // {
        //   //     request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        //   // }

        //   // return await base.SendAsync(request, cancellationToken);
        //}
    }
}
