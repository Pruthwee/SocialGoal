using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using SocialGoal.Model.Models;
using SocialGoal.Service;
using SocialGoal.Web.ViewModels;

namespace SocialGoal.ViewComponents
{
    /// <summary>Replaces Html.RenderAction("MyGoals", "Goal").</summary>
    public class MyGoalsViewComponent : ViewComponent
    {
        private readonly IGoalService goalService;

        public MyGoalsViewComponent(IGoalService goalService)
        {
            this.goalService = goalService;
        }

        public IViewComponentResult Invoke()
        {
            string userid = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            var goals = goalService.GetMyGoals(userid);
            return View("~/Views/Goal/_MyGoalsView.cshtml", goals);
        }
    }

    /// <summary>Replaces Html.RenderAction("GoalsFollowing", "Goal").</summary>
    public class GoalsFollowingViewComponent : ViewComponent
    {
        private readonly IGoalService goalService;
        private readonly ISupportService supportService;

        public GoalsFollowingViewComponent(IGoalService goalService, ISupportService supportService)
        {
            this.goalService = goalService;
            this.supportService = supportService;
        }

        public IViewComponentResult Invoke()
        {
            var followed = supportService.GetUserSupportedGoals(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier), goalService);
            return View("~/Views/Goal/_FollowedGoals.cshtml", followed);
        }
    }

    /// <summary>Replaces Html.RenderAction("DisplayUpdates", "Goal", id).</summary>
    public class GoalUpdatesViewComponent : ViewComponent
    {
        private readonly IGoalService goalService;
        private readonly IUpdateService updateService;
        private readonly IUpdateSupportService updateSupportService;
        private readonly IMapper mapper;

        public GoalUpdatesViewComponent(IGoalService goalService, IUpdateService updateService, IUpdateSupportService updateSupportService, IMapper mapper)
        {
            this.goalService = goalService;
            this.updateService = updateService;
            this.updateSupportService = updateSupportService;
            this.mapper = mapper;
        }

        public IViewComponentResult Invoke(int id)
        {
            var updatesList = mapper.Map<IEnumerable<Update>, IEnumerable<UpdateViewModel>>(updateService.GetUpdatesByGoal(id));
            foreach (var item in updatesList)
            {
                item.IsSupported = updateSupportService.IsUpdateSupported(item.UpdateId, UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier));
            }
            UpdateListViewModel updates = new UpdateListViewModel()
            {
                Updates = updatesList,
                Metric = goalService.GetGoal(id).Metric,
                Target = goalService.GetGoal(id).Target,
            };
            return View("~/Views/Goal/_UpdateView.cshtml", updates);
        }
    }

    /// <summary>Replaces Html.RenderAction("DisplayUpdates", "Group", id).</summary>
    public class GroupUpdatesViewComponent : ViewComponent
    {
        private readonly IGroupGoalService groupGoalService;
        private readonly IGroupUpdateService groupUpdateService;
        private readonly IGroupUpdateSupportService groupUpdateSupportService;
        private readonly IGroupUserService groupUserService;
        private readonly IGroupUpdateUserService groupUpdateUserService;
        private readonly IMapper mapper;

        public GroupUpdatesViewComponent(IGroupGoalService groupGoalService, IGroupUpdateService groupUpdateService, IGroupUpdateSupportService groupUpdateSupportService, IGroupUserService groupUserService, IGroupUpdateUserService groupUpdateUserService, IMapper mapper)
        {
            this.groupGoalService = groupGoalService;
            this.groupUpdateService = groupUpdateService;
            this.groupUpdateSupportService = groupUpdateSupportService;
            this.groupUserService = groupUserService;
            this.groupUpdateUserService = groupUpdateUserService;
            this.mapper = mapper;
        }

        public IViewComponentResult Invoke(int id)
        {
            var updatesList = mapper.Map<IEnumerable<GroupUpdate>, IEnumerable<GroupUpdateViewModel>>(groupUpdateService.GetUpdatesByGoal(id));
            foreach (var item in updatesList)
            {
                item.IsSupported = groupUpdateSupportService.IsUpdateSupported(item.GroupUpdateId, UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier), groupUserService);
                item.UserId = groupUpdateUserService.GetGroupUpdateUser(item.GroupUpdateId).Id;
            }
            GroupUpdateListViewModel updates = new GroupUpdateListViewModel()
            {
                GroupUpdates = updatesList,
                Metric = groupGoalService.GetGroupGoal(id).Metric,
                Target = groupGoalService.GetGroupGoal(id).Target
            };
            return View("~/Views/Group/_UpdateView.cshtml", updates);
        }
    }

    /// <summary>
    /// Replaces Html.Action("NoOfSupports" | "NoOfComments" | "GoalProgress", ...) of the Goal and Group controllers.
    /// </summary>
    public class UpdateStatViewComponent : ViewComponent
    {
        private readonly IUpdateSupportService updateSupportService;
        private readonly ICommentService commentService;
        private readonly IUpdateService updateService;
        private readonly IGroupUpdateSupportService groupUpdateSupportService;
        private readonly IGroupCommentService groupCommentService;
        private readonly IGroupUpdateService groupUpdateService;

        public UpdateStatViewComponent(IUpdateSupportService updateSupportService, ICommentService commentService, IUpdateService updateService, IGroupUpdateSupportService groupUpdateSupportService, IGroupCommentService groupCommentService, IGroupUpdateService groupUpdateService)
        {
            this.updateSupportService = updateSupportService;
            this.commentService = commentService;
            this.updateService = updateService;
            this.groupUpdateSupportService = groupUpdateSupportService;
            this.groupCommentService = groupCommentService;
            this.groupUpdateService = groupUpdateService;
        }

        /// <param name="scope">"Goal" or "Group"</param>
        /// <param name="stat">NoOfSupports, NoOfComments or GoalProgress</param>
        /// <param name="id">the id of the update</param>
        public IViewComponentResult Invoke(string scope, string stat, int id)
        {
            bool group = scope == "Group";
            string value;
            switch (stat)
            {
                case "NoOfSupports":
                    value = (group ? groupUpdateSupportService.GetSupportcount(id) : updateSupportService.GetSupportcount(id)).ToString();
                    break;
                case "NoOfComments":
                    value = (group ? groupCommentService.GetCommentcount(id) : commentService.GetCommentcount(id)).ToString();
                    break;
                case "GoalProgress":
                    value = (group ? groupUpdateService.Progress(id) : updateService.Progress(id)).ToString();
                    break;
                default:
                    value = string.Empty;
                    break;
            }
            return new HtmlContentViewComponentResult(new HtmlString(value));
        }
    }

    /// <summary>Replaces Html.Action("NoOfUsers" | "GetNumberOfRequests", "Group", ...).</summary>
    public class GroupStatViewComponent : ViewComponent
    {
        private readonly IGroupUserService groupUserService;
        private readonly IGroupRequestService groupRequestService;

        public GroupStatViewComponent(IGroupUserService groupUserService, IGroupRequestService groupRequestService)
        {
            this.groupUserService = groupUserService;
            this.groupRequestService = groupRequestService;
        }

        /// <param name="stat">NoOfUsers or GetNumberOfRequests</param>
        /// <param name="id">the id of the group</param>
        public IViewComponentResult Invoke(string stat, int id)
        {
            string value;
            switch (stat)
            {
                case "NoOfUsers":
                    value = groupUserService.GetGroupUsersCount(id).ToString();
                    break;
                case "GetNumberOfRequests":
                    value = groupRequestService.GetGroupRequestsForGroup(id).Count().ToString();
                    break;
                default:
                    value = string.Empty;
                    break;
            }
            return new HtmlContentViewComponentResult(new HtmlString(value));
        }
    }

    /// <summary>Replaces Html.Action("GetNumberOfInvitations", "Notification").</summary>
    public class NotificationCountViewComponent : ViewComponent
    {
        private readonly IGroupInvitationService groupInvitationService;
        private readonly ISupportInvitationService supportInvitationService;
        private readonly IFollowRequestService followRequestService;

        public NotificationCountViewComponent(IGroupInvitationService groupInvitationService, ISupportInvitationService supportInvitationService, IFollowRequestService followRequestService)
        {
            this.groupInvitationService = groupInvitationService;
            this.supportInvitationService = supportInvitationService;
            this.followRequestService = followRequestService;
        }

        public IViewComponentResult Invoke()
        {
            var userId = UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
            var count = groupInvitationService.GetGroupInvitationsForUser(userId).Count() + supportInvitationService.GetSupportInvitationsForUser(userId).Count() + followRequestService.GetFollowRequestsForUser(userId).Count();
            return new HtmlContentViewComponentResult(new HtmlString(count.ToString()));
        }
    }

    /// <summary>Replaces Html.RenderAction("GroupsView", "Group").</summary>
    public class MyGroupsViewComponent : ViewComponent
    {
        private readonly IGroupUserService groupUserService;
        private readonly IGroupService groupService;
        private readonly IMapper mapper;

        public MyGroupsViewComponent(IGroupUserService groupUserService, IGroupService groupService, IMapper mapper)
        {
            this.groupUserService = groupUserService;
            this.groupService = groupService;
            this.mapper = mapper;
        }

        public IViewComponentResult Invoke()
        {
            var groupIds = groupUserService.GetGroupAdminUsers(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier));
            var groups = groupService.GetGroupsForUser(groupIds);
            var groupsList = mapper.Map<IEnumerable<Group>, IEnumerable<GroupsItemViewModel>>(groups);
            return View("~/Views/Group/_GroupView.cshtml", groupsList);
        }
    }

    /// <summary>Replaces Html.RenderAction("FollowedGroups", "Group").</summary>
    public class FollowedGroupsViewComponent : ViewComponent
    {
        private readonly IGroupUserService groupUserService;
        private readonly IGroupService groupService;

        public FollowedGroupsViewComponent(IGroupUserService groupUserService, IGroupService groupService)
        {
            this.groupUserService = groupUserService;
            this.groupService = groupService;
        }

        public IViewComponentResult Invoke()
        {
            List<Group> groups = new List<Group> { };
            var groupids = groupUserService.GetFollowedGroups(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier));
            foreach (var item in groupids)
            {
                var group = groupService.GetGroup(item);
                groups.Add(group);
            }
            return View("~/Views/Group/FollowedGroups.cshtml", groups);
        }
    }

    /// <summary>Replaces Html.Action("ReportPage", ...) of the Goal and Group controllers.</summary>
    public class ReportPageViewComponent : ViewComponent
    {
        /// <param name="scope">"Goal" or "Group"</param>
        public IViewComponentResult Invoke(string scope)
        {
            return View(scope == "Group" ? "~/Views/Group/ReportPage.cshtml" : "~/Views/Goal/Reportpage.cshtml");
        }
    }

    /// <summary>Replaces Html.Action("InviteUser", "Goal", id).</summary>
    public class GoalInviteUserViewComponent : ViewComponent
    {
        private readonly IGoalService goalService;

        public GoalInviteUserViewComponent(IGoalService goalService)
        {
            this.goalService = goalService;
        }

        public IViewComponentResult Invoke(int id)
        {
            return View("~/Views/Goal/_SupportInvite.cshtml", goalService.GetGoal(id));
        }
    }

    /// <summary>Replaces Html.Action("ImageUpload", "Account").</summary>
    public class ImageUploadViewComponent : ViewComponent
    {
        private readonly IUserService userService;

        public ImageUploadViewComponent(IUserService userService)
        {
            this.userService = userService;
        }

        public IViewComponentResult Invoke()
        {
            UploadImageViewModel imageVM = new UploadImageViewModel();
            imageVM.LocalPath = userService.GetUser(UserClaimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)).ProfilePicUrl;
            return View("~/Views/Account/ImageUpload.cshtml", imageVM);
        }
    }
}
