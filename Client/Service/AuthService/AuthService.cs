
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Security.Claims;


namespace WhatsappCloudApp.Client.Service.AuthService
{
    public class AuthService : IAuthService
    {
        private readonly ILocalStorageService _localStorage;
        private readonly AuthenticationStateProvider _provider;
        private readonly NavigationManager nav;
        private readonly HttpClient httpClient;

        public AuthService(ILocalStorageService localStorage,AuthenticationStateProvider provider,NavigationManager nav,HttpClient httpClient)
        {
            _localStorage = localStorage;
            _provider = provider;
            this.nav = nav;
            this.httpClient = httpClient;
            //httpClient.BaseAddress = new Uri("http://localhost:5000");
        }
        
        public async Task<string> GetEmail()
        {

            var authState = await _provider.GetAuthenticationStateAsync();
            var user = authState.User;
            if (user.Identity.IsAuthenticated)
            {
                var claim = user.FindFirst(ClaimTypes.Email);
                if (claim != null)
                {
                    
                    return claim.Value;
                    

                }
                else
                {
                    return null;
                }

            }
            else
            {

                return null;
            }
        }

        public async Task<HttpClient> GetHttpClient()
        {
            
            var token = await _localStorage.GetItemAsync<string>("token");
            if(httpClient.DefaultRequestHeaders.Authorization==null)
             httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("bearer", token);
            
            return  httpClient;
        }

        public async Task<string> GetId()
        {
            var authState = await _provider.GetAuthenticationStateAsync();
            var user = authState.User;
            if (user.Identity.IsAuthenticated)
            {
                var claim = user.FindFirst("id");
                if (claim != null)
                {
                   
                    return claim.Value;

                }
                else
                {
                    return null;
                }
               
            }
            else
            {
               await LogOut();
                return null;

            }
        }

        public async Task<string> GetRole()
        {
            var authState = await _provider.GetAuthenticationStateAsync();
            var user = authState.User;
            if (user.Identity.IsAuthenticated)
            {
                var claim = user.FindFirst(ClaimTypes.Role);
                if (claim != null)
                {
                    
                    return claim.Value;

                }
                else
                {
                    return null;
                }

            }
            else
            {
                await LogOut();
                return null;
            }
        }

        public async Task<string> getToken()
        {
           return await _localStorage.GetItemAsync<string>("token");
        }

        public async Task<string> GetUserName()
        {
            var authState = await _provider.GetAuthenticationStateAsync();
            var user = authState.User;
            if (user.Identity.IsAuthenticated)
            {
                var claim = user.FindFirst(ClaimTypes.Name);
                if (claim != null)
                {
                    
                    return claim.Value;

                }
                else
                {
                    return null;
                }

            }
            else
            {
               await LogOut();
                return null;

            }
        }

        public async Task LogOut()
        {
            httpClient.DefaultRequestHeaders.Authorization = null;
            await _localStorage.RemoveItemAsync("token");
            await _provider.GetAuthenticationStateAsync();
        }
    }
}
