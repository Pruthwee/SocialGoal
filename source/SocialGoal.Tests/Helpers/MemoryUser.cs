using System;
using System.Collections.Generic;

namespace SocialGoal.Tests.Helpers
{
    /// <summary>A simple user used by the tests to get an id and a name (was an ASP.NET Identity 1.0 IUser).</summary>
    public class MemoryUser
    {
        public MemoryUser(string name)
        {
            Id = Guid.NewGuid().ToString();
            UserName = name;
        }

        public virtual string Id { get; set; }
        public virtual string UserName { get; set; }
        public virtual string PasswordHash { get; set; }
        public virtual string SecurityStamp { get; set; }
    }
}
