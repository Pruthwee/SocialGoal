using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace SocialGoal.Model.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            DateCreated = DateTime.Now;
        }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string ProfilePicUrl { get; set; }

        public DateTime DateCreated { get; set; }

        public DateTime? LastLoginTime { get; set; }

        public bool Activated { get; set; }

        public int RoleId { get; set; }

        /// <summary>
        /// Column kept from the ASP.NET Identity 1.0 schema (table per hierarchy discriminator of AspNetUsers).
        /// </summary>
        public string Discriminator { get; set; } = nameof(ApplicationUser);

        public virtual ICollection<Goal> Goals { get; set; }

        public virtual ICollection<FollowUser> FollowFromUser { get; set; }

        public virtual ICollection<FollowUser> FollowToUser { get; set; }

        public virtual ICollection<GroupRequest> GroupRequests { get; set; }

        public string DisplayName
        {
            get { return FirstName + " " + LastName; }
        }
    }
}
