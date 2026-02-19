using Auth.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Auth.API.Data
{
    public class AuthDBContext : DbContext
    {
        public AuthDBContext(DbContextOptions<AuthDBContext> options)
            : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Authentication> Authentication => Set<Authentication>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<ConversationParticipant> ConversationParticipants => Set<ConversationParticipant>();
        public DbSet<DirectMessage> DirectMessages => Set<DirectMessage>();
        public DbSet<UserPreferences> UserPreferences => Set<UserPreferences>();
        public DbSet<Group> Groups => Set<Group>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===============================
            // USER - USER PREFERENCES (1:1)
            // ===============================

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.HasOne(u => u.Preferences)
                      .WithOne(p => p.User)
                      .HasForeignKey<UserPreferences>(p => p.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<UserPreferences>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.HasIndex(p => p.UserId)
                      .IsUnique();

                entity.Property(p => p.ProfileVisibility)
                      .IsRequired();

                entity.Property(p => p.EmailNotification)
                      .HasDefaultValue(true);
            });

            // ===============================
            // AUTHENTICATION - USER (1:1)
            // ===============================

            modelBuilder.Entity<Authentication>(entity =>
            {
                entity.HasKey(a => a.Id);

                entity.HasOne(a => a.User)
                      .WithOne(u => u.Authentication)
                      .HasForeignKey<Authentication>(a => a.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===============================
            // POST - USER (N:1)
            // ===============================

            modelBuilder.Entity<Post>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.HasOne(p => p.User)
                      .WithMany(u => u.Posts)
                      .HasForeignKey(p => p.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ===============================
            // CONVERSATION
            // ===============================

            modelBuilder.Entity<Conversation>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Type).IsRequired();
                entity.HasIndex(c => c.Type);
            });

            // ===============================
            // CONVERSATION PARTICIPANTS
            // ===============================

            modelBuilder.Entity<ConversationParticipant>(entity =>
            {
                entity.HasKey(cp => cp.Id);

                entity.HasOne(cp => cp.Conversation)
                      .WithMany(c => c.Participants)
                      .HasForeignKey(cp => cp.ConversationId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(cp => cp.User)
                      .WithMany()
                      .HasForeignKey(cp => cp.UserId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(cp => new { cp.ConversationId, cp.UserId })
                      .IsUnique();
            });

            // ===============================
            // DIRECT MESSAGE
            // ===============================

            modelBuilder.Entity<DirectMessage>(entity =>
            {
                entity.HasKey(dm => dm.Id);

                entity.HasOne(dm => dm.Conversation)
                      .WithMany(c => c.Messages)
                      .HasForeignKey(dm => dm.ConversationId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(dm => dm.Sender)
                      .WithMany()
                      .HasForeignKey(dm => dm.SenderId)
                      .IsRequired()
                      .OnDelete(DeleteBehavior.Restrict);

                entity.Property(dm => dm.Content).IsRequired();
                entity.HasIndex(dm => dm.ConversationId);
            });

            // ===============================
            // GROUP
            // ===============================

            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(g => g.Id);

                entity.HasIndex(g => new { g.UserId, g.Title })
                      .IsUnique();
            });
        }
    }
}
