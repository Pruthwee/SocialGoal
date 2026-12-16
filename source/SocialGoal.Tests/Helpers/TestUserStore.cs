using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SocialGoal.Model.Models;

namespace SocialGoal.Tests.Helpers
{
    /// <summary>
    /// In-memory ASP.NET Core Identity user store for the tests (was an ASP.NET Identity 1.0 store).
    /// </summary>
    public class TestUserStore :
        IUserStore<ApplicationUser>,
        IUserLoginStore<ApplicationUser>,
        IUserRoleStore<ApplicationUser>,
        IUserClaimStore<ApplicationUser>,
        IUserPasswordStore<ApplicationUser>,
        IUserSecurityStampStore<ApplicationUser>
    {
        private readonly Dictionary<string, ApplicationUser> users;
        private readonly Dictionary<string, List<UserLoginInfo>> logins = new Dictionary<string, List<UserLoginInfo>>();
        private readonly Dictionary<string, List<string>> roles = new Dictionary<string, List<string>>();
        private readonly Dictionary<string, List<Claim>> claims = new Dictionary<string, List<Claim>>();

        public TestUserStore()
        {
            users = new Dictionary<string, ApplicationUser>()
            {
                { "TestUser1", new ApplicationUser {FirstName="Sharon", UserName="Sharon", Id="15e8cda1-3ea3-473d-902f-b62aa55816db"}},
                { "TestUser2", new ApplicationUser {FirstName="adarsh", UserName="adarsh", Id="67e6yda1-3ea3-473d-902f-b62er55816db"}},
                { "TestUser3", new ApplicationUser {FirstName="Shiju",  UserName="Shiju",  Id="78e5fda1-3ea3-473d-902f-b62aa86716db"}}
            };
        }

        public IQueryable<ApplicationUser> Users
        {
            get { return users.Values.AsQueryable(); }
        }

        public void Dispose()
        {
        }

        #region IUserStore

        public Task<string> GetUserIdAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.Id);
        }

        public Task<string> GetUserNameAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.UserName);
        }

        public Task SetUserNameAsync(ApplicationUser user, string userName, CancellationToken cancellationToken)
        {
            user.UserName = userName;
            return Task.CompletedTask;
        }

        public Task<string> GetNormalizedUserNameAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.NormalizedUserName);
        }

        public Task SetNormalizedUserNameAsync(ApplicationUser user, string normalizedName, CancellationToken cancellationToken)
        {
            user.NormalizedUserName = normalizedName;
            return Task.CompletedTask;
        }

        public Task<IdentityResult> CreateAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            users[user.Id] = user;
            return Task.FromResult(IdentityResult.Success);
        }

        public Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            users[user.Id] = user;
            return Task.FromResult(IdentityResult.Success);
        }

        public Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<ApplicationUser> FindByIdAsync(string userId, CancellationToken cancellationToken)
        {
            if (users.ContainsKey(userId))
            {
                return Task.FromResult(users[userId]);
            }
            return Task.FromResult<ApplicationUser>(null);
        }

        public Task<ApplicationUser> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
        {
            foreach (ApplicationUser user in users.Values)
            {
                if (string.Equals(user.UserName, normalizedUserName, StringComparison.OrdinalIgnoreCase))
                    return Task.FromResult(user);
            }
            return Task.FromResult<ApplicationUser>(null);
        }

        #endregion

        #region IUserLoginStore

        public Task AddLoginAsync(ApplicationUser user, UserLoginInfo login, CancellationToken cancellationToken)
        {
            if (!logins.ContainsKey(user.Id)) logins[user.Id] = new List<UserLoginInfo>();
            logins[user.Id].Add(login);
            return Task.CompletedTask;
        }

        public Task RemoveLoginAsync(ApplicationUser user, string loginProvider, string providerKey, CancellationToken cancellationToken)
        {
            if (logins.ContainsKey(user.Id))
            {
                logins[user.Id].RemoveAll(l => l.LoginProvider == loginProvider && l.ProviderKey == providerKey);
            }
            return Task.CompletedTask;
        }

        public Task<IList<UserLoginInfo>> GetLoginsAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            IList<UserLoginInfo> result = logins.ContainsKey(user.Id) ? logins[user.Id].ToList() : new List<UserLoginInfo>();
            return Task.FromResult(result);
        }

        public Task<ApplicationUser> FindByLoginAsync(string loginProvider, string providerKey, CancellationToken cancellationToken)
        {
            foreach (var entry in logins)
            {
                if (entry.Value.Any(l => l.LoginProvider == loginProvider && l.ProviderKey == providerKey))
                {
                    return Task.FromResult(users.Values.FirstOrDefault(u => u.Id == entry.Key));
                }
            }
            return Task.FromResult<ApplicationUser>(null);
        }

        #endregion

        #region IUserRoleStore

        public Task AddToRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken)
        {
            if (!roles.ContainsKey(user.Id)) roles[user.Id] = new List<string>();
            roles[user.Id].Add(roleName);
            return Task.CompletedTask;
        }

        public Task RemoveFromRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken)
        {
            if (roles.ContainsKey(user.Id)) roles[user.Id].Remove(roleName);
            return Task.CompletedTask;
        }

        public Task<IList<string>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult<IList<string>>(new List<string>());
        }

        public Task<bool> IsInRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken)
        {
            return Task.FromResult(true);
        }

        public Task<IList<ApplicationUser>> GetUsersInRoleAsync(string roleName, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region IUserClaimStore

        public Task<IList<Claim>> GetClaimsAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult<IList<Claim>>(new List<Claim>());
        }

        public Task AddClaimsAsync(ApplicationUser user, IEnumerable<Claim> userClaims, CancellationToken cancellationToken)
        {
            if (!claims.ContainsKey(user.Id)) claims[user.Id] = new List<Claim>();
            claims[user.Id].AddRange(userClaims);
            return Task.CompletedTask;
        }

        public Task ReplaceClaimAsync(ApplicationUser user, Claim claim, Claim newClaim, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task RemoveClaimsAsync(ApplicationUser user, IEnumerable<Claim> userClaims, CancellationToken cancellationToken)
        {
            if (claims.ContainsKey(user.Id))
            {
                foreach (var claim in userClaims.ToList()) claims[user.Id].Remove(claim);
            }
            return Task.CompletedTask;
        }

        public Task<IList<ApplicationUser>> GetUsersForClaimAsync(Claim claim, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region IUserPasswordStore / IUserSecurityStampStore

        public Task SetPasswordHashAsync(ApplicationUser user, string passwordHash, CancellationToken cancellationToken)
        {
            user.PasswordHash = passwordHash;
            return Task.CompletedTask;
        }

        public Task<string> GetPasswordHashAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.PasswordHash);
        }

        public Task<bool> HasPasswordAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.PasswordHash != null);
        }

        public Task SetSecurityStampAsync(ApplicationUser user, string stamp, CancellationToken cancellationToken)
        {
            user.SecurityStamp = stamp;
            return Task.CompletedTask;
        }

        public Task<string> GetSecurityStampAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            return Task.FromResult(user.SecurityStamp);
        }

        #endregion
    }
}
