using System;
using System.Threading.Tasks;

namespace SocialGoal.Web.Mailers
{
    public interface IUserMailer
    {
        Task WelcomeAsync();
        Task InviteAsync(string email, Guid groupIdToken);
        Task SupportAsync(string email, Guid goalIdToken);
        Task ResetPasswordAsync(string email, Guid passwordResetToken);
        Task InviteNewUserAsync(string email, Guid registrationToken);
    }
}
