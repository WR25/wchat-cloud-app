using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
   


    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        [EmailAddress]
        public string Email { get; set; }
        
        public string Password { get; set; }= string.Empty;
        public string Role { get; set; } = "isEmploy";
        public List<Team> Teams { get; set; } = new List<Team>();
        public List<ConvTeam> ConvTeams { get; set; } = new List<ConvTeam>();

        public List<AdressIPUser> AdressIPs { get; set; } = new List<AdressIPUser>();



    }
}
