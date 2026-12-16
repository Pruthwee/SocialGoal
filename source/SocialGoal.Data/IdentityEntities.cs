using System;

namespace SocialGoal.Data.Models
{
    public class ApplicationRole
    {
        public ApplicationRole()
        {
            Id = Guid.NewGuid().ToString();
        }

        public string Id { get; set; }

        public string Name { get; set; }
    }

    public class ApplicationUserRole
    {
        public string UserId { get; set; }

        public string RoleId { get; set; }

        public virtual SocialGoal.Model.Models.ApplicationUser User { get; set; }

        public virtual ApplicationRole Role { get; set; }
    }

    public class ApplicationUserLogin
    {
        public string LoginProvider { get; set; }

        public string ProviderKey { get; set; }

        public string UserId { get; set; }

        public virtual SocialGoal.Model.Models.ApplicationUser User { get; set; }
    }

    public class ApplicationUserClaim
    {
        public int Id { get; set; }

        public string UserId { get; set; }

        public string ClaimType { get; set; }

        public string ClaimValue { get; set; }

        public virtual SocialGoal.Model.Models.ApplicationUser User { get; set; }
    }
}
