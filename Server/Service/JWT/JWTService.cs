using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using WhatsappCloudApp.Shared;
namespace WhatsappCloudApp.Service.JWT
{
    public class JWTService : IJWTService
    {
        private readonly IConfiguration _configuration;

        public JWTService(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string CreatToken(User user)
        {
            var claims = new[]
            {
        new Claim("id",user.Id.ToString()),
        new Claim(ClaimTypes.Name, user.LastName+" "+user.FirstName),
        new Claim(ClaimTypes.Role,user.Role),
        new Claim(ClaimTypes.Email,user.Email)
    };

            // Generate the symmetric security key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value!));

            // Create the signing credentials with the key and algorithm
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            // Create the JWT token with the claims, signing credentials, and expiration time
            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddHours(12), // Token will expire in 1 hour
                signingCredentials: creds);

            // Serialize the token to a string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string CreatTokenadmin(User user)
        {
            var claims = new[]
    {
        new Claim(ClaimTypes.Name, user.Email),
        new Claim(ClaimTypes.Role, "isAdmin")
    };

            // Generate the symmetric security key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value!));

            // Create the signing credentials with the key and algorithm
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create the JWT token with the claims, signing credentials, and expiration time
            var token = new JwtSecurityToken(
                //issuer: "YourWebsite.com",
                //audience: "YourWebsite.com",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds);

            // Serialize the token to a string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string ReadJWT(string jwt)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetSection("AppSettings:Token").Value!));

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = securityKey,
                ValidateIssuer = false,
                ValidateAudience = false
            };
            string validationName;
            string validationIsAdmin;
            try
            {
                var claimsPrincipal = tokenHandler.ValidateToken(jwt, validationParameters, out var validatedToken);


                //Console.WriteLine("Subject: " + claimsPrincipal.FindFirst(ClaimTypes.Name).Value);
                //Console.WriteLine("IsAdmin: " + claimsPrincipal.FindFirst("isAdmin").Value);
                validationName = claimsPrincipal.FindFirst(ClaimTypes.Name).Value;
                //validationIsAdmin = claimsPrincipal.FindFirst("isAdmin").Value;

            }
            catch (Exception ex)
            {
                return null;
            }
            return validationName;
        }

        public bool ReadJWTadmin(string jwt)
        {
            throw new NotImplementedException();
        }
    }
}

