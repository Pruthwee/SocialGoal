using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SocialGoal.Model.Models;
using SocialGoal.Service;
using SocialGoal.Web.Services;
using SocialGoal.Web.ViewModels;

namespace SocialGoal.ViewComponents
{
    /// <summary>Replaces Html.Action("RemoveAccountList", "Account") (a child action).</summary>
    public class RemoveAccountListViewComponent : ViewComponent
    {
        private readonly UserManager<ApplicationUser> userManager;

        public RemoveAccountListViewComponent(UserManager<ApplicationUser> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var user = await userManager.FindByIdAsync(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier));
            var linkedAccounts = await userManager.GetLoginsAsync(user);
            ViewBag.ShowRemoveButton = (user != null && user.PasswordHash != null) || linkedAccounts.Count > 1;
            return View("~/Views/Account/_RemoveAccountPartial.cshtml", linkedAccounts);
        }
    }

    /// <summary>Replaces Html.Action("UserNotification", "Home", new { id }).</summary>
    public class UserNotificationViewComponent : ViewComponent
    {
        private readonly IGoalService goalService;
        private readonly ICommentService commentService;
        private readonly IUpdateService updateService;
        private readonly ISupportService supportService;
        private readonly IUserService userService;
        private readonly IGroupService groupService;
        private readonly IGroupUserService groupUserService;
        private readonly IGroupGoalService groupGoalService;
        private readonly IGroupUpdateService groupupdateService;
        private readonly IGroupCommentService groupcommentService;
        private readonly ICommentUserService commentUserService;
        private readonly CreateNotificationList notificationListCreation = new CreateNotificationList();

        public UserNotificationViewComponent(IGoalService goalService, ICommentService commentService, IUpdateService updateService, ISupportService supportService, IUserService userService, IGroupService groupService, IGroupUserService groupUserService, IGroupGoalService groupGoalService, IGroupUpdateService groupupdateService, IGroupCommentService groupcommentService, ICommentUserService commentUserService)
        {
            this.goalService = goalService;
            this.commentService = commentService;
            this.updateService = updateService;
            this.supportService = supportService;
            this.userService = userService;
            this.groupService = groupService;
            this.groupUserService = groupUserService;
            this.groupGoalService = groupGoalService;
            this.groupupdateService = groupupdateService;
            this.groupcommentService = groupcommentService;
            this.commentUserService = commentUserService;
        }

        public IViewComponentResult Invoke(string id)
        {
            HomeViewModel dashboard = new HomeViewModel()
            {
                Notification = notificationListCreation.GetProfileNotifications(id, goalService, commentService, updateService, supportService, userService, groupService, groupUserService, groupGoalService, groupcommentService, groupupdateService, commentUserService)
            };
            return View("~/Views/Home/Notification.cshtml", dashboard);
        }
    }
}
