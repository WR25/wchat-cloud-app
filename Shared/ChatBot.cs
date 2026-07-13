using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class ChatBot
    {
        public int Id { get; set; }
        public int idTeam { get; set; }= 0;
        public string IdWhatsapp { get; set; }= string.Empty;
        public List<AutoAnswer> AutoAnswers { get; set; }= new List<AutoAnswer>();

    }
}
