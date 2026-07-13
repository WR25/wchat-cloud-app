
using Google.Apis.Drive.v3.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Net.Sockets;
using System.Net;
using WhatsappCloudApp.Server.Service.AdressIPUser_Service;
using WhatsappCloudApp.Server.Service.JWT;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Service.JWT;
using WhatsappCloudApp.Service.User_Service;
using WhatsappCloudApp.Shared;
using User = WhatsappCloudApp.Shared.User;


namespace WhatsappCloudApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJWTService _jWTService;
        private readonly ReadCookies _readCookies;
        private readonly IMetaService _metaService;
        public static TimedDictionary<string, User> timedDict = new TimedDictionary<string, User>(600000);
        public UserController(IUserService userService, IJWTService jWTService, ReadCookies readCookies,
            IMetaService metaService)
        {

            _userService = userService;
            _jWTService = jWTService;
            _readCookies = readCookies;
            _metaService = metaService;
        }
        [Authorize(Roles = "isAdmin,isEmploy")]
        [HttpGet]
        public async Task<ActionResult<List<User>>> Get()
        {


            var result = await _userService.GetUsers();
            if (result == null)
                return BadRequest("not found");
            return Ok(result);
        }
        [Authorize(Roles = "isAdmin")]
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {


            var result = await _userService.GetUser(id);
            if (result == null) return NotFound("not found");
            return Ok(result);
        }
        [Authorize(Roles = "isAdmin")]
        [HttpPut]
        public async Task<IActionResult> UpdateUser(User user)
        {


            var result = await _userService.UpdatUser(user);
            if (result == null) return NotFound("not found");
            return Ok(result);
        }
        [Authorize(Roles = "isAdmin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {


            var result = await _userService.DeletUser(id);
            if (result == null) return NotFound("not found");
            return Ok(result);
        }
        [HttpGet("findemail")]
        public async Task<ActionResult<bool>> findemail(string email)
        {
            bool check = await _userService.findemail(email);
            return Ok(check);
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(UserDTO userDTO)
        {
            var check = await _userService.findemail(userDTO.Email);
            if (!check)
            {
                return NotFound("not register");
            }
            var result = await _userService.LoginUser(userDTO.Email, userDTO.PasswordHash);

            if (result == null)
            {
                return BadRequest("password wrong");
            }
            var ip = HttpContext.Connection.RemoteIpAddress.ToString();
            //if (!result.AdressIPs.Where(x => x.ip == ip).Any())
            //{
            //    var code = new Random().Next(100000, 999999).ToString();
            //    timedDict.Add(code, result);

            //    Console.WriteLine("code : " + code);
            //   // await _metaService.SendAuthoficationcode(code, result.Phone);

            //    return Accepted();
            //}
            //else
            //{
            //    result.AdressIPs.FirstOrDefault(x => x.ip == ip).LastTimeConnect = DateTime.Now;
            //    await _userService.UpdatUser(result);
            //}

            var token = _jWTService.CreatToken(result);
            HttpContext.Response.Cookies.Append("token", token, new CookieOptions
            {

                Expires = DateTime.Now.AddDays(1),
                HttpOnly = true,
                Secure = false,
                IsEssential = true,
                SameSite = SameSiteMode.Lax // Or SameSiteMode.Strict
            });

            return Ok(token);
        }
        [HttpPost("verify")]
        public async Task<IActionResult> Verification(VerificationCode verificationCode)
        {
            string code = verificationCode.Code;
            var httpClient = new HttpClient();
            try
            {

                var result = timedDict.Get(code);
                if (result == null)
                {
                    return BadRequest("code not valid try again ");
                }

                // Getting the IP address
                var ip = HttpContext.Connection.RemoteIpAddress.ToString();
                if (ip == "::1")
                {
                    ip = await httpClient.GetStringAsync("https://api.ipify.org");
                    
                }
                // Getting the User-Agent (browser information)
                var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();
                var uaParser = UAParser.Parser.GetDefault();
                var clientInfo = uaParser.Parse(userAgent);
                Console.WriteLine($"Browser: {clientInfo.UA.Family} {clientInfo.UA.Major}");
                Console.WriteLine($"OS: {clientInfo.OS.Family} {clientInfo.OS.Major}");
                //get Localisation

                var response = await httpClient.GetStringAsync($"https://ipinfo.io/{ip}/json");
                dynamic locationInfo = JsonConvert.DeserializeObject(response);
                Console.WriteLine($"{locationInfo.city}, {locationInfo.region}, {locationInfo.country}");
                result.AdressIPs.Add(new AdressIPUser { ip = ip, DateLogin = DateTime.Now, NameDevice = clientInfo?.Device.Family, NameBrowser = clientInfo?.UA?.Family + " " + clientInfo?.UA?.Major, NameOS = clientInfo?.OS?.Family, NameCountry = locationInfo?.country, NameRegion = locationInfo?.region, NameCity = locationInfo?.city });


                //result.AdressIPs.Add(new AdressIPUser { ip = ip, DateLogin = DateTime.Now });
                await _userService.UpdatUser(result);

                var token = _jWTService.CreatToken(result);
                HttpContext.Response.Cookies.Append("token", token, new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(1),
                    HttpOnly = true,
                    Secure = false,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax // Or SameSiteMode.Strict
                });

                return Ok(token);
            }
            catch (Exception e)
            {
                return BadRequest("code not valid try login again ");
            }
        }



        [HttpPost("register")]
        public async Task<ActionResult<User>> Register(User user)
        {
            bool check = await _userService.findemail(user.Email);
            if (check)
            {
                return BadRequest("ready Excet");
            }
            else
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
                var result = await _userService.RegisterUser(user);
                return Ok(result);

            }
        }
    }
}
