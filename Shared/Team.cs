using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatsappCloudApp.Shared
{
    public class Team
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string IDwhatsapp { get; set; } = null;
        public string IdFolderDrive { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Description { get; set; }=string.Empty;
        [NotMapped]
        public User ProjectManager { get; set; } = new User();
        public List<User> Users { get; set; } = new List<User>();
        
        public List <Conversation> Conversations { get; set; }=new List<Conversation>();
        public List<Contact> Contacts { get; set; }=new List<Contact>();
        

    }
}
