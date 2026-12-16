using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using SocialGoal.Model.Models;
using System;
using System.Collections.Generic;
using SocialGoal.Data.Configuration;

namespace SocialGoal.Data.Models
{
    [DbConfigurationType(typeof(SocialGoalDbConfiguration))]
    public class SocialGoalEntities : DbContext
    {

        public SocialGoalEntities(string nameOrConnectionString)
            : base(nameOrConnectionString)
        {
        }

        // ASP.NET Identity tables (same tables and columns as the ASP.NET Identity 1.0 schema)
        public DbSet<ApplicationUser> Users { get; set; }
        public DbSet<ApplicationRole> Roles { get; set; }
        public DbSet<ApplicationUserRole> UserRoles { get; set; }
        public DbSet<ApplicationUserLogin> UserLogins { get; set; }
        public DbSet<ApplicationUserClaim> UserClaims { get; set; }

        public DbSet<Goal> Goals { get; set; }
        public DbSet<Focus> Focuses { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Update> Updates { get; set; }
        //public DbSet<User> Users { get; set; }
        public DbSet<Metric> Metrics { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<GroupUser> GroupUsers { get; set; }
        public DbSet<SecurityToken> SecurityTokens { get; set; }
        public DbSet<Support> Support { get; set; }
        public DbSet<GroupInvitation> GroupInvitation { get; set; }
        public DbSet<SupportInvitation> SupportInvitation { get; set; }
        public DbSet<GroupGoal> GroupGoal { get; set; }
        public DbSet<UserProfile> UserProfile { get; set; }
        public DbSet<GoalStatus> GoalStatus { get; set; }
        public DbSet<GroupUpdate> GroupUpdate { get; set; }
        public DbSet<GroupComment> GroupComment { get; set; }
        public DbSet<GroupRequest> GroupRequests { get; set; }
        public DbSet<FollowRequest> FollowRequest { get; set; }
        public DbSet<FollowUser> FollowUser { get; set; }
        public DbSet<GroupUpdateUser> GroupUpdateUsers { get; set; }
        public DbSet<GroupCommentUser> GroupCommentUsers { get; set; }
        public DbSet<CommentUser> CommentUsers { get; set; }
        public DbSet<UpdateSupport> UpdateSupports { get; set; }
        public DbSet<GroupUpdateSupport> GroupUpdateSupports { get; set; }
   

        public virtual void Commit()
        {
            base.SaveChanges();
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            ConfigureIdentity(modelBuilder);

            modelBuilder.Configurations.Add(new CommentConfiguration());
            modelBuilder.Configurations.Add(new CommentUserConfiguration());
            modelBuilder.Configurations.Add(new FocusConfiguration());
            modelBuilder.Configurations.Add(new FollowRequestConfiguration());
            modelBuilder.Configurations.Add(new FollowUserConfiguration());
            modelBuilder.Configurations.Add(new GoalConfiguration());
            modelBuilder.Configurations.Add(new GoalStatusConfiguration());
            modelBuilder.Configurations.Add(new GroupCommentConfiguration());
            modelBuilder.Configurations.Add(new GroupCommentUserConfguration());
            modelBuilder.Configurations.Add(new GroupConfiguration());
            modelBuilder.Configurations.Add(new GroupGoalConfiguration());
            modelBuilder.Configurations.Add(new GroupInvitationConfiguration());
            modelBuilder.Configurations.Add(new GroupRequestConfiguration());
            modelBuilder.Configurations.Add(new GroupUpdateSupportConfiguration());
            modelBuilder.Configurations.Add(new GroupUpdateUserConfiguration());
            modelBuilder.Configurations.Add(new GroupUserConfiguration());
            modelBuilder.Configurations.Add(new MetricConfiguration());
            modelBuilder.Configurations.Add(new RegistrationTokenConfiguration());
            modelBuilder.Configurations.Add(new SupportConfiguration());
            modelBuilder.Configurations.Add(new SupportInvitationConfiguration());
            modelBuilder.Configurations.Add(new UpdateConfiguration());
            modelBuilder.Configurations.Add(new UpdateSupportConfiguration());
            modelBuilder.Configurations.Add(new UserProfileConfiguration());

        }

        /// <summary>
        /// Maps the ASP.NET Core Identity user to the table and columns that ASP.NET Identity 1.0 created,
        /// so that the database schema and the stored password hashes stay as they were.
        /// </summary>
        private static void ConfigureIdentity(DbModelBuilder modelBuilder)
        {
            var user = modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");
            user.HasKey(u => u.Id);
            user.Property(u => u.UserName).IsRequired().HasMaxLength(256);
            // Members of the ASP.NET Core IdentityUser that have no column in the existing schema.
            user.Ignore(u => u.NormalizedUserName);
            user.Ignore(u => u.NormalizedEmail);
            user.Ignore(u => u.EmailConfirmed);
            user.Ignore(u => u.ConcurrencyStamp);
            user.Ignore(u => u.PhoneNumber);
            user.Ignore(u => u.PhoneNumberConfirmed);
            user.Ignore(u => u.TwoFactorEnabled);
            user.Ignore(u => u.LockoutEnd);
            user.Ignore(u => u.LockoutEnabled);
            user.Ignore(u => u.AccessFailedCount);
            user.Ignore(u => u.DisplayName);

            var role = modelBuilder.Entity<ApplicationRole>().ToTable("AspNetRoles");
            role.HasKey(r => r.Id);
            role.Property(r => r.Name).IsRequired().HasMaxLength(256);

            var userRole = modelBuilder.Entity<ApplicationUserRole>().ToTable("AspNetUserRoles");
            userRole.HasKey(r => new { r.UserId, r.RoleId });
            userRole.HasRequired<ApplicationUser>(r => r.User).WithMany().HasForeignKey(r => r.UserId);
            userRole.HasRequired<ApplicationRole>(r => r.Role).WithMany().HasForeignKey(r => r.RoleId);

            var login = modelBuilder.Entity<ApplicationUserLogin>().ToTable("AspNetUserLogins");
            login.HasKey(l => new { l.UserId, l.LoginProvider, l.ProviderKey });
            login.HasRequired<ApplicationUser>(l => l.User).WithMany().HasForeignKey(l => l.UserId);

            var claim = modelBuilder.Entity<ApplicationUserClaim>().ToTable("AspNetUserClaims");
            claim.HasKey(c => c.Id);
            claim.Property(c => c.UserId).HasColumnName("User_Id");
            claim.HasRequired<ApplicationUser>(c => c.User).WithMany().HasForeignKey(c => c.UserId);
        }
    }
}
