using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using SocialGoal.Data.Models;
using SocialGoal.Model.Models;

namespace SocialGoal.Data.Identity
{
    /// <summary>
    /// ASP.NET Core Identity user store over the Entity Framework 6 context.
    /// It reads and writes the tables created by ASP.NET Identity 1.0 (AspNetUsers, AspNetUserLogins,
    /// AspNetUserRoles, AspNetRoles, AspNetUserClaims), so existing accounts, logins and password hashes keep working.
    /// </summary>
    public class ApplicationUserStore :
        IUserStore<ApplicationUser>,
        IUserPasswordStore<ApplicationUser>,
        IUserSecurityStampStore<ApplicationUser>,
        IUserLoginStore<ApplicationUser>,
        IUserRoleStore<ApplicationUser>,
        IUserClaimStore<ApplicationUser>
    {
        private readonly SocialGoalEntities context;

        public ApplicationUserStore(SocialGoalEntities context)
        {
            this.context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public void Dispose()
        {
            context.Dispose();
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

        public async Task<IdentityResult> CreateAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            context.Users.Add(user);
            await context.SaveChangesAsync(cancellationToken);
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> UpdateAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            if (context.Entry(user).State == EntityState.Detached)
            {
                context.Users.Attach(user);
            }
            context.Entry(user).State = EntityState.Modified;
            await context.SaveChangesAsync(cancellationToken);
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> DeleteAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            context.Users.Remove(user);
            await context.SaveChangesAsync(cancellationToken);
            return IdentityResult.Success;
        }

        public Task<ApplicationUser> FindByIdAsync(string userId, CancellationToken cancellationToken)
        {
            return context.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);
        }

        public Task<ApplicationUser> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
        {
            return context.Users.FirstOrDefaultAsync(u => u.UserName.ToUpper() == normalizedUserName, cancellationToken);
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

        #region IUserLoginStore

        public async Task AddLoginAsync(ApplicationUser user, UserLoginInfo login, CancellationToken cancellationToken)
        {
            context.UserLogins.Add(new ApplicationUserLogin
            {
                UserId = user.Id,
                LoginProvider = login.LoginProvider,
                ProviderKey = login.ProviderKey
            });
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveLoginAsync(ApplicationUser user, string loginProvider, string providerKey, CancellationToken cancellationToken)
        {
            var entry = await context.UserLogins.FirstOrDefaultAsync(
                l => l.UserId == user.Id && l.LoginProvider == loginProvider && l.ProviderKey == providerKey, cancellationToken);
            if (entry != null)
            {
                context.UserLogins.Remove(entry);
                await context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<IList<UserLoginInfo>> GetLoginsAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            var logins = await context.UserLogins.Where(l => l.UserId == user.Id).ToListAsync(cancellationToken);
            return logins.Select(l => new UserLoginInfo(l.LoginProvider, l.ProviderKey, l.LoginProvider)).ToList();
        }

        public async Task<ApplicationUser> FindByLoginAsync(string loginProvider, string providerKey, CancellationToken cancellationToken)
        {
            var login = await context.UserLogins.FirstOrDefaultAsync(
                l => l.LoginProvider == loginProvider && l.ProviderKey == providerKey, cancellationToken);
            if (login == null)
            {
                return null;
            }
            return await context.Users.FirstOrDefaultAsync(u => u.Id == login.UserId, cancellationToken);
        }

        #endregion

        #region IUserRoleStore

        public async Task AddToRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken)
        {
            var role = await FindRoleAsync(roleName, cancellationToken);
            if (role == null)
            {
                throw new InvalidOperationException("Role '" + roleName + "' does not exist.");
            }
            context.UserRoles.Add(new ApplicationUserRole { UserId = user.Id, RoleId = role.Id });
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveFromRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken)
        {
            var role = await FindRoleAsync(roleName, cancellationToken);
            if (role == null)
            {
                return;
            }
            var userRole = await context.UserRoles.FirstOrDefaultAsync(r => r.UserId == user.Id && r.RoleId == role.Id, cancellationToken);
            if (userRole != null)
            {
                context.UserRoles.Remove(userRole);
                await context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<IList<string>> GetRolesAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            var names = await (from ur in context.UserRoles
                               join r in context.Roles on ur.RoleId equals r.Id
                               where ur.UserId == user.Id
                               select r.Name).ToListAsync(cancellationToken);
            return names;
        }

        public async Task<bool> IsInRoleAsync(ApplicationUser user, string roleName, CancellationToken cancellationToken)
        {
            var role = await FindRoleAsync(roleName, cancellationToken);
            if (role == null)
            {
                return false;
            }
            return await context.UserRoles.AnyAsync(r => r.UserId == user.Id && r.RoleId == role.Id, cancellationToken);
        }

        public async Task<IList<ApplicationUser>> GetUsersInRoleAsync(string roleName, CancellationToken cancellationToken)
        {
            var role = await FindRoleAsync(roleName, cancellationToken);
            if (role == null)
            {
                return new List<ApplicationUser>();
            }
            return await (from ur in context.UserRoles
                          join u in context.Users on ur.UserId equals u.Id
                          where ur.RoleId == role.Id
                          select u).ToListAsync(cancellationToken);
        }

        private Task<ApplicationRole> FindRoleAsync(string roleName, CancellationToken cancellationToken)
        {
            var normalized = roleName == null ? null : roleName.ToUpperInvariant();
            return context.Roles.FirstOrDefaultAsync(r => r.Name.ToUpper() == normalized, cancellationToken);
        }

        #endregion

        #region IUserClaimStore

        public async Task<IList<Claim>> GetClaimsAsync(ApplicationUser user, CancellationToken cancellationToken)
        {
            var claims = await context.UserClaims.Where(c => c.UserId == user.Id).ToListAsync(cancellationToken);
            return claims.Select(c => new Claim(c.ClaimType, c.ClaimValue)).ToList();
        }

        public async Task AddClaimsAsync(ApplicationUser user, IEnumerable<Claim> claims, CancellationToken cancellationToken)
        {
            foreach (var claim in claims)
            {
                context.UserClaims.Add(new ApplicationUserClaim { UserId = user.Id, ClaimType = claim.Type, ClaimValue = claim.Value });
            }
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task ReplaceClaimAsync(ApplicationUser user, Claim claim, Claim newClaim, CancellationToken cancellationToken)
        {
            var rows = await context.UserClaims
                .Where(c => c.UserId == user.Id && c.ClaimType == claim.Type && c.ClaimValue == claim.Value)
                .ToListAsync(cancellationToken);
            foreach (var row in rows)
            {
                row.ClaimType = newClaim.Type;
                row.ClaimValue = newClaim.Value;
            }
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task RemoveClaimsAsync(ApplicationUser user, IEnumerable<Claim> claims, CancellationToken cancellationToken)
        {
            foreach (var claim in claims)
            {
                var type = claim.Type;
                var value = claim.Value;
                var rows = await context.UserClaims
                    .Where(c => c.UserId == user.Id && c.ClaimType == type && c.ClaimValue == value)
                    .ToListAsync(cancellationToken);
                foreach (var row in rows)
                {
                    context.UserClaims.Remove(row);
                }
            }
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IList<ApplicationUser>> GetUsersForClaimAsync(Claim claim, CancellationToken cancellationToken)
        {
            var type = claim.Type;
            var value = claim.Value;
            return await (from c in context.UserClaims
                          join u in context.Users on c.UserId equals u.Id
                          where c.ClaimType == type && c.ClaimValue == value
                          select u).ToListAsync(cancellationToken);
        }

        #endregion
    }
}
