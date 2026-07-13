using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Security.Principal;
using WhatsappCloudApp.Shared;


namespace WhatsappCloudApp.Server.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions options) : base(options)
        {

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            try
            {
                optionsBuilder.UseSqlServer("Server=localhost;Database=WhatsappCloudApp;MultipleActiveResultSets=True;TrustServerCertificate=True;Trusted_connection=true");

            }
            catch
            {
                optionsBuilder.UseSqlServer("Server=localhost;Database=WhatsappCloudApp;MultipleActiveResultSets=True;TrustServerCertificate=True;Trusted_connection=true");

            }
            
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Phone> Phones { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Block> Blocks { get; set; }
        public DbSet<MyEntityWithFile> MyEntityWithFiles { get; set; }
        public DbSet<StickerWtp> StickerWtps { get; set; }
        public DbSet<TemplateMessage> templateMessages { get; set; }
        public DbSet<QRMessage> QRMessages { get; set; }
        public DbSet<ConvTeam> ConvTeams { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<ChatBot> ChatBots { get; set; }
        public DbSet<AutoAnswer> AutoAnswers { get; set; }
        public DbSet<AdressIPUser> AdressIPUsers { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Team>()
                .HasMany(t => t.Users)
                .WithMany(u => u.Teams)
                .UsingEntity(j => j.ToTable("TeamUsers"));

            modelBuilder.Entity<ConvTeam>()
                .HasMany(t => t.Users)
                .WithMany(u => u.ConvTeams)
                .UsingEntity(j => j.ToTable("ConvTeamUser"));

            modelBuilder.Entity<Team>().
                HasMany(t => t.Contacts)
                .WithMany(c => c.Teams).
                UsingEntity(j => j.ToTable("TeamContacts"));
            ;

        }
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Get all phones that are being deleted
            var deletedPhones = ChangeTracker.Entries<Phone>()
                .Where(p => p.State == EntityState.Deleted)
                .Select(p => p.Entity)
                .ToList();

            // For each deleted phone, delete associated conversations
            foreach (var phone in deletedPhones)
            {
                var conversations = Conversations.Where(c => c.from == phone.Numberphone).ToList();
                foreach (var conversation in conversations)
                {
                    Conversations.Remove(conversation);
                }
            }

            // Get all conversations that are being deleted
            var deletedConversations = ChangeTracker.Entries<Conversation>()
                .Where(c => c.State == EntityState.Deleted)
                .Select(c => c.Entity)
                .ToList();

            // For each deleted conversation, delete associated messages
            foreach (var conversation in deletedConversations)
            {
                var messages = Messages.Where(m => m.From == conversation.from || m.To == conversation.To).ToList();
                foreach (var message in messages)
                {
                    Messages.Remove(message);
                }
            }
            //code if team delete also delete convteam who have same name
            var deletedTeams = ChangeTracker.Entries<Team>()
                .Where(t => t.State == EntityState.Deleted)
                .Select(t => t.Entity)
                .ToList();

            foreach (var team in deletedTeams)
            {
                var convTeams = ConvTeams.Where(ct => ct.Name == team.Name).ToList();
                foreach (var convTeam in convTeams)
                {
                    ConvTeams.Remove(convTeam);
                }
            }
            // Call the base SaveChangesAsync method to save these changes
            return await base.SaveChangesAsync(cancellationToken);
        }



    }
}
