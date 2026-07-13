using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace WhatsappCloudApp.Server.Service.JWT
{
    public class ReadCookies
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ReadCookies(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string ReadTokenFromCookies()
        {
            string token = _httpContextAccessor.HttpContext.Request.Cookies["token"];
            if (!string.IsNullOrEmpty(token))
            {
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtToken = tokenHandler.ReadJwtToken(token);
                Console.WriteLine("Value of the cookie is: " + jwtToken);
                return jwtToken.ToString();
            }
            else
            {
                return null;
            }
        }
        public string GetIdFromToken()
        {
            string token = _httpContextAccessor.HttpContext.Request.Cookies["token"];
            if (!string.IsNullOrEmpty(token))
            {
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtToken = tokenHandler.ReadJwtToken(token);
                string id = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "id")?.Value;
                return id;
            }
            else
            {
                return null;
            }
        }
        public string GetRoleFromToken()
        {
            string token = _httpContextAccessor.HttpContext.Request.Cookies["token"];
            if (!string.IsNullOrEmpty(token))
            {
                JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();
                JwtSecurityToken jwtToken = tokenHandler.ReadJwtToken(token);
                string id = jwtToken.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.Role)?.Value;
                return id;
            }
            else
            {
                return null;
            }
        }
        
    }
}
