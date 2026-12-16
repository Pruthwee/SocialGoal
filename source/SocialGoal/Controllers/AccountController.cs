using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SocialGoal.Models;
using SocialGoal.Web.Core.Extensions;
using SocialGoal.Data.Models;
using SocialGoal.Model.Models;
using SocialGoal.Service;
using SocialGoal.Web.Mailers;
using SocialGoal.Web.ViewModels;
using AutoMapper;
using System.IO;
using System.Net.Http;
using SocialGoal.Properties;
using SocialGoal.Web.Helpers;
using SkiaSharp;

namespace SocialGoal.Web.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private IUserService userService;
        private IUserProfileService userProfileService;
        private IGoalService goalService;
        private IUpdateService updateService;
        private ICommentService commentService;
        private IFollowRequestService followRequestService;
        private IFollowUserService followUserService;
        private ISecurityTokenService securityTokenService;
        private UserManager<ApplicationUser> UserManager;
        private readonly IMapper mapper;
        private readonly IWebHostEnvironment environment;
        private static readonly HttpClient httpClient = new HttpClient();
        public AccountController(IUserService userService, IUserProfileService userProfileService, IGoalService goalService, IUpdateService updateService, ICommentService commentService, IFollowRequestService followRequestService, IFollowUserService followUserService, ISecurityTokenService securityTokenService, UserManager<ApplicationUser> userManager, IMapper mapper, IWebHostEnvironment environment)
        {
            this.mapper = mapper;
            this.environment = environment;
            this.userService = userService;
            this.userProfileService = userProfileService;
            this.goalService = goalService;
            this.updateService = updateService;
            this.commentService = commentService;
            this.followRequestService = followRequestService;
            this.followUserService = followUserService;
            this.securityTokenService = securityTokenService;
            this.UserManager = userManager;
        }

        //
        // GET: /Account/Login
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            if (Request.Query["guid"].Count > 0)
                SocialGoalSessionFacade.SetJoinGroupOrGoal(HttpContext.Session, Request.Query["guid"]);
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        //
        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                var user = await UserManager.FindByNameAsync(model.Email);
                if (user != null && !await UserManager.CheckPasswordAsync(user, model.Password))
                {
                    user = null;
                }
                if (user != null)
                {
                    await SignInAsync(user, model.RememberMe);
                    return RedirectToLocal(returnUrl);
                }
                else
                {
                    ModelState.AddModelError("", "Invalid username or password.");
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // GET: /Account/Register
        [AllowAnonymous]
        public ActionResult Register()
        {
            return View();
        }

        //
        // POST: /Account/Register
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser() { UserName = model.UserName };
                var result = await UserManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    var userId = user.Id;
                    var userName = user.UserName;
                    userProfileService.CreateUserProfile(userId);
                    await SignInAsync(user, isPersistent: false);
                    if (SocialGoalSessionFacade.GetJoinGroupOrGoal(HttpContext.Session) != null)
                    {
                        string groupOrGoalJoinToken = SocialGoalSessionFacade.GetJoinGroupOrGoal(HttpContext.Session);
                        if (groupOrGoalJoinToken.StartsWith("gr:"))
                        {
                            Guid groupIdToken = new Guid(groupOrGoalJoinToken.Substring(3));
                            TempData["grToken"] = groupIdToken;
                            return RedirectToAction("AddGroupUser", "EmailRequest");
                        }
                        else if (groupOrGoalJoinToken.StartsWith("go:"))
                        {
                            Guid goalIdToken = new Guid(groupOrGoalJoinToken.Substring(3));
                            TempData["goToken"] = goalIdToken;
                            return RedirectToAction("AddSupportToGoal", "EmailRequest");
                        }
                    }
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    AddErrors(result);
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }
        
        //
        // POST: /Account/Disassociate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Disassociate(string loginProvider, string providerKey)
        {
            ManageMessageId? message = null;
            IdentityResult result = await UserManager.RemoveLoginAsync(await CurrentUserAsync(), loginProvider, providerKey);
            if (result.Succeeded)
            {
                message = ManageMessageId.RemoveLoginSuccess;
            }
            else
            {
                message = ManageMessageId.Error;
            }
            return RedirectToAction("Manage", new { Message = message });
        }

        //
        // GET: /Account/Manage
        public async Task<ActionResult> Manage(ManageMessageId? message)
        {
            ViewBag.StatusMessage =
                message == ManageMessageId.ChangePasswordSuccess ? "Your password has been changed."
                : message == ManageMessageId.SetPasswordSuccess ? "Your password has been set."
                : message == ManageMessageId.RemoveLoginSuccess ? "The external login was removed."
                : message == ManageMessageId.Error ? "An error has occurred."
                : "";
            ViewBag.HasLocalPassword = await HasPasswordAsync();
            ViewBag.ReturnUrl = Url.Action("Manage");
            return View();
        }

        //
        // POST: /Account/Manage
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Manage(ManageUserViewModel model)
        {
            bool hasPassword = await HasPasswordAsync();
            ViewBag.HasLocalPassword = hasPassword;
            ViewBag.ReturnUrl = Url.Action("Manage");
            if (hasPassword)
            {
                if (ModelState.IsValid)
                {
                    IdentityResult result = await UserManager.ChangePasswordAsync(await CurrentUserAsync(), model.OldPassword, model.NewPassword);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.ChangePasswordSuccess });
                    }
                    else
                    {
                        AddErrors(result);
                    }
                }
            }
            else
            {
                // User does not have a password so remove any validation errors caused by a missing OldPassword field
                ModelState.TryGetValue("OldPassword", out var state);
                if (state != null)
                {
                    state.Errors.Clear();
                    state.ValidationState = Microsoft.AspNetCore.Mvc.ModelBinding.ModelValidationState.Valid;
                }

                if (ModelState.IsValid)
                {
                    IdentityResult result = await UserManager.AddPasswordAsync(await CurrentUserAsync(), model.NewPassword);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("Manage", new { Message = ManageMessageId.SetPasswordSuccess });
                    }
                    else
                    {
                        AddErrors(result);
                    }
                }
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        //
        // POST: /Account/ExternalLogin
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLogin(string provider, string returnUrl)
        {
            // Request a redirect to the external login provider
            return await ChallengeProviderAsync(provider, Url.Action("ExternalLoginCallback", "Account", new { ReturnUrl = returnUrl }), null);
        }

        //
        // GET: /Account/ExternalLoginCallback
        [AllowAnonymous]
        public async Task<ActionResult> ExternalLoginCallback(string returnUrl)
        {
            var loginInfo = await GetExternalLoginInfoAsync(null);
            if (loginInfo == null)
            {
                return RedirectToAction("Login");
            }

            // Sign in the user with this external login provider if the user already has a login
            var user = await UserManager.FindByLoginAsync(loginInfo.LoginProvider, loginInfo.ProviderKey);
            if (user != null)
            {
                await SignInAsync(user, isPersistent: false);
                return RedirectToLocal(returnUrl);
            }
            else
            {
                // If the user does not have an account, then prompt the user to create an account
                ViewBag.ReturnUrl = returnUrl;
                ViewBag.LoginProvider = loginInfo.LoginProvider;
                return View("ExternalLoginConfirmation", new ExternalLoginConfirmationViewModel { UserName = loginInfo.DefaultUserName });
            }
        }

        //
        // POST: /Account/LinkLogin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> LinkLogin(string provider)
        {
            // Request a redirect to the external login provider to link a login for the current user
            return await ChallengeProviderAsync(provider, Url.Action("LinkLoginCallback", "Account"), User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        //
        // GET: /Account/LinkLoginCallback
        public async Task<ActionResult> LinkLoginCallback()
        {
            var loginInfo = await GetExternalLoginInfoAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (loginInfo == null)
            {
                return RedirectToAction("Manage", new { Message = ManageMessageId.Error });
            }
            var result = await UserManager.AddLoginAsync(await CurrentUserAsync(), new UserLoginInfo(loginInfo.LoginProvider, loginInfo.ProviderKey, loginInfo.LoginProvider));
            if (result.Succeeded)
            {
                return RedirectToAction("Manage");
            }
            return RedirectToAction("Manage", new { Message = ManageMessageId.Error });
        }

        //
        // POST: /Account/ExternalLoginConfirmation
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ExternalLoginConfirmation(ExternalLoginConfirmationViewModel model, string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Manage");
            }

            if (ModelState.IsValid)
            {
                // Get the information about the user from the external login provider
                var info = await GetExternalLoginInfoAsync(null);
                if (info == null)
                {
                    return View("ExternalLoginFailure");
                }
                var user = new ApplicationUser() { UserName = model.UserName };
                var result = await UserManager.CreateAsync(user);
                if (result.Succeeded)
                {
                    result = await UserManager.AddLoginAsync(user, new UserLoginInfo(info.LoginProvider, info.ProviderKey, info.LoginProvider));
                    if (result.Succeeded)
                    {
                        await SignInAsync(user, isPersistent: false);
                        return RedirectToLocal(returnUrl);
                    }
                }
                AddErrors(result);
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        //
        // POST: /Account/LogOff
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<ActionResult> LogOff()
        {
            await AuthenticationManager.SignOutAsync(HttpContext, CookieAuthenticationDefaults.AuthenticationScheme, null);
            SocialGoalSessionFacade.Clear(HttpContext.Session);
            return RedirectToAction("Index", "Home");
        }

        //
        // GET: /Account/ExternalLoginFailure
        [AllowAnonymous]
        public ActionResult ExternalLoginFailure()
        {
            return View();
        }

        [AllowAnonymous]
        public PartialViewResult LoginPartial()
        {
            return PartialView("_LoginPartial", new LoginViewModel());
        }

        [AllowAnonymous]
        public PartialViewResult RegisterPartial()
        {
            return PartialView("_Registerpartial", new RegisterViewModel());
        }

        [NonAction]
        public IEnumerable<ApplicationUser> SearchUser(string name)
        {
            var users = userService.SearchUser(name);
            return users;
        }

        public ActionResult ImageUpload()
        {
            UploadImageViewModel imageVM = new UploadImageViewModel();
            imageVM.LocalPath = userService.GetUser(User.FindFirstValue(ClaimTypes.NameIdentifier)).ProfilePicUrl;
            return PartialView(imageVM);
        }

        [HttpPost]
        public async Task<ActionResult> UploadImage(UploadImageViewModel model)
        {
            //Check if all simple data annotations are valid
            if (ModelState.IsValid)
            {
                //Prepare the needed variables
                SKBitmap original = null;
                var name = "newimagefile";
                var errorField = string.Empty;

                try
                {
                    if (model.IsUrl)
                    {
                        errorField = "Url";
                        name = GetUrlFileName(model.Url);
                        original = await GetImageFromUrlAsync(model.Url);
                    }
                    else if (model.File != null)
                    {
                        errorField = "File";
                        name = Path.GetFileNameWithoutExtension(model.File.FileName);
                        using (var stream = model.File.OpenReadStream())
                        {
                            original = SKBitmap.Decode(stream);
                        }
                    }

                    //If we had success so far
                    if (original != null)
                    {
                        using (var img = CreateImage(original, model.X, model.Y, model.Width, model.Height))
                        {
                            var fileName = Guid.NewGuid().ToString();
                            var oldFilepath = userService.GetUser(User.FindFirstValue(ClaimTypes.NameIdentifier)).ProfilePicUrl;
                            var oldFile = MapPath(oldFilepath);
                            //Demo purposes only - save image in the file system
                            var fn = MapPath("~/Content/ProfilePics/" + fileName + ".png");
                            using (var encoded = SKImage.FromBitmap(img).Encode(SKEncodedImageFormat.Png, 100))
                            using (var output = System.IO.File.Create(fn))
                            {
                                encoded.SaveTo(output);
                            }
                            userService.SaveImageURL(User.FindFirstValue(ClaimTypes.NameIdentifier), "~/Content/ProfilePics/" + fileName + ".png");
                            if (oldFile != null && System.IO.File.Exists(oldFile))
                            {
                                System.IO.File.Delete(oldFile);
                            }
                        }
                        return RedirectToAction("UserProfile", new { id = User.FindFirstValue(ClaimTypes.NameIdentifier) });
                    }
                    else //Otherwise we add an error and return to the (previous) view with the model data
                        ModelState.AddModelError(errorField, Resources.UploadError);
                }
                finally
                {
                    if (original != null)
                    {
                        original.Dispose();
                    }
                }
            }

            return View("ImageUpload", model);
        }

        /// <summary>
        /// Maps an application relative path (~/Content/...) to a file in the web root, as Server.MapPath did.
        /// </summary>
        private string MapPath(string virtualPath)
        {
            if (string.IsNullOrEmpty(virtualPath))
            {
                return null;
            }
            var relative = virtualPath.StartsWith("~/") ? virtualPath.Substring(2) : virtualPath.TrimStart('/');
            return Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), relative.Replace('/', Path.DirectorySeparatorChar));
        }

        /// <summary>
        /// Gets an image from the specified URL.
        /// </summary>
        /// <param name="url">The URL containing an image.</param>
        /// <returns>The image, or null when the URL is not an absolute URL.</returns>
        async Task<SKBitmap> GetImageFromUrlAsync(string url)
        {
            if (!Uri.IsWellFormedUriString(url, UriKind.Absolute))
                return null;

            var bytes = await httpClient.GetByteArrayAsync(url);
            return SKBitmap.Decode(bytes);
        }

        /// <summary>
        /// Gets the filename that is placed under a certain URL.
        /// </summary>
        /// <param name="url">The URL which should be investigated for a file name.</param>
        /// <returns>The file name.</returns>
        string GetUrlFileName(string url)
        {
            var parts = url.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
            var last = parts[parts.Length - 1];
            return Path.GetFileNameWithoutExtension(last);
        }

        /// <summary>
        /// Creates a small image out of a larger image.
        /// </summary>
        /// <param name="original">The original image which should be cropped (will remain untouched).</param>
        /// <param name="x">The value where to start on the x axis.</param>
        /// <param name="y">The value where to start on the y axis.</param>
        /// <param name="width">The width of the final image.</param>
        /// <param name="height">The height of the final image.</param>
        /// <returns>The cropped image.</returns>
        SKBitmap CreateImage(SKBitmap original, int x, int y, int width, int height)
        {
            var img = new SKBitmap(width, height);
            using (var canvas = new SKCanvas(img))
            {
                canvas.Clear(SKColors.Transparent);
                canvas.DrawBitmap(original, -x, -y);
            }
            return img;
        }


        private IEnumerable<string> GetErrorsFromModelState()
        {
            return ModelState.SelectMany(x => x.Value.Errors.Select(error => error.ErrorMessage));
        }

        [HttpGet]
        public ViewResult UserProfile(string id)
        {
            var currentuserid = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = userService.GetUserProfile(id);
            var userdetail = userProfileService.GetUser(id);
            UserProfileViewModel userprofile = new UserProfileViewModel()
            {
                FirstName = userdetail.FirstName,
                LastName = userdetail.LastName,
                Email = userdetail.Email,
                UserName = user.UserName,
                DateCreated = user.DateCreated,
                LastLoginTime = user.LastLoginTime,
                UserId = user.Id,
                ProfilePicUrl = user.ProfilePicUrl,
                DateOfBirth = userdetail.DateOfBirth,
                Gender = userdetail.Gender,
                Address = userdetail.Address,
                City = userdetail.City,
                State = userdetail.State,
                Country = userdetail.Country,
                ZipCode = userdetail.ZipCode,
                ContactNo = userdetail.ContactNo,
            };
            if (followRequestService.RequestSent((User.FindFirstValue(ClaimTypes.NameIdentifier)), id))
            {
                userprofile.RequestSent = true;
            }
            if (followUserService.IsFollowing(currentuserid, id))
            {
                userprofile.Following = true;
            }
            return View(userprofile);
        }


        public ActionResult EditBasicInfo()
        {
            var user = userProfileService.GetUser(User.FindFirstValue(ClaimTypes.NameIdentifier));
            UserProfileFormModel editUser = mapper.Map<UserProfile, UserProfileFormModel>(user);
            if (user == null)
            {
                return NotFound();
            }
            return PartialView("EditBasicInfo", editUser);
        }

        public ActionResult EditPersonalInfo()
        {
            var user = userProfileService.GetUser(User.FindFirstValue(ClaimTypes.NameIdentifier));
            UserProfileFormModel editUser = mapper.Map<UserProfile, UserProfileFormModel>(user);
            if (user == null)
            {
                return NotFound();
            }
            return PartialView("EditPersonalInfo", editUser);
        }


        [HttpPost]
        public ActionResult EditProfile(UserProfileFormModel editedProfile)
        {
            UserProfile user = mapper.Map<UserProfileFormModel, UserProfile>(editedProfile);
            ApplicationUser applicationUser = userService.GetUser(editedProfile.UserId);
            applicationUser.FirstName = editedProfile.FirstName;
            applicationUser.LastName = editedProfile.LastName;
            applicationUser.Email = editedProfile.Email;
            if (ModelState.IsValid)
            {
                userService.UpdateUser(applicationUser);
                userProfileService.UpdateUserProfile(user);
                return RedirectToAction("UserProfile", new { id = editedProfile.UserId });
            }
            return PartialView("EditProfile", editedProfile);
        }


        public ActionResult FollowRequest(string id)
        {
            var followRequestFormModel = new FollowRequestFormModel()
            {
                FromUserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                ToUserId = id,
                FromUser = userService.GetUser(User.FindFirstValue(ClaimTypes.NameIdentifier)),
                ToUser = userService.GetUser(id)
            };
            var followRequest = mapper.Map<FollowRequestFormModel, FollowRequest>(followRequestFormModel);
            followRequestService.CreateFollowRequest(followRequest);
            return RedirectToAction("UserProfile", new { id = followRequestFormModel.ToUserId });
        }


        public ActionResult AcceptRequest(string touserid, string fromuserid)
        {
            var newFollowUser = new FollowUser()
            {
                Accepted = true,
                FromUserId = fromuserid,
                ToUserId = touserid,
                FromUser = userService.GetUser(fromuserid),
                ToUser = userService.GetUser(touserid)
            };
            followUserService.CreateFollowUserFromRequest(newFollowUser, followRequestService);
            return RedirectToAction("Index", "Notification");
        }

        public ActionResult RejectRequest(string toUserId, string fromuserId)
        {
            followRequestService.DeleteFollowRequest(fromuserId, toUserId);
            return RedirectToAction("Index", "Notification");
        }

        public ActionResult Unfollow(string id)
        {
            followUserService.DeleteFollowUser(id, User.FindFirstValue(ClaimTypes.NameIdentifier));
            return RedirectToAction("UserProfile", new { id = id });

        }


        /// <summary>
        /// Followed users by page
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public ActionResult Followers(int page = 0)
        {
            var users = followUserService.GetFollowers(User.FindFirstValue(ClaimTypes.NameIdentifier), page, 10);
            var followers = mapper.Map<IEnumerable<ApplicationUser>, IEnumerable<FollowersViewModel>>(users);

            if (Request.IsAjaxRequest())
            {
                if (followers.Count() != 0)
                    return PartialView("_FollowersView", followers);
                else
                    return new EmptyResult();
            }

            return View("FollowerUsers", followers);
        }

        /// <summary>
        /// following users by page
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        public ActionResult Followings(int page = 0)
        {
            var users = followUserService.GetFollowings(User.FindFirstValue(ClaimTypes.NameIdentifier), page, 10);
            var followings = mapper.Map<IEnumerable<ApplicationUser>, IEnumerable<FollowingViewModel>>(users);

            if (Request.IsAjaxRequest())
            {
                if (followings.Count() != 0)
                    return PartialView("_FollowingsView", followings);
                else
                    return new EmptyResult();
            }

            return View("FollowingUsers", followings);
        }


        #region Helpers
        // Used for XSRF protection when adding external logins
        private const string XsrfKey = "XsrfId";
        private const string LoginProviderKey = "LoginProvider";

        private IAuthenticationService _authnManager;

        // Settable so that it can be replaced in tests
        public IAuthenticationService AuthenticationManager
        {
            get
            {
                if (_authnManager == null)
                    _authnManager = HttpContext.RequestServices.GetRequiredService<IAuthenticationService>();
                return _authnManager;
            }
            set { _authnManager = value; }
        }

        private async Task<ApplicationUser> CurrentUserAsync()
        {
            return await UserManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        private async Task SignInAsync(ApplicationUser user, bool isPersistent)
        {
            await AuthenticationManager.SignOutAsync(HttpContext, IdentityConstants.ExternalScheme, null);

            var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme, ClaimTypes.Name, ClaimTypes.Role);
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, user.Id, ClaimValueTypes.String));
            identity.AddClaim(new Claim(ClaimTypes.Name, user.UserName, ClaimValueTypes.String));
            identity.AddClaim(new Claim("http://schemas.microsoft.com/accesscontrolservice/2010/07/claims/identityprovider", "ASP.NET Identity", ClaimValueTypes.String));
            foreach (var role in await UserManager.GetRolesAsync(user))
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, role, ClaimValueTypes.String));
            }
            foreach (var claim in await UserManager.GetClaimsAsync(user))
            {
                identity.AddClaim(claim);
            }

            await AuthenticationManager.SignInAsync(HttpContext, CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), new AuthenticationProperties() { IsPersistent = isPersistent });
        }

        private async Task<ActionResult> ChallengeProviderAsync(string provider, string redirectUri, string userId)
        {
            var schemes = HttpContext.RequestServices.GetService<IAuthenticationSchemeProvider>();
            if (string.IsNullOrEmpty(provider) || schemes == null || await schemes.GetSchemeAsync(provider) == null)
            {
                return RedirectToAction("ExternalLoginFailure");
            }

            var properties = new AuthenticationProperties() { RedirectUri = redirectUri };
            properties.Items[LoginProviderKey] = provider;
            if (userId != null)
            {
                properties.Items[XsrfKey] = userId;
            }
            return Challenge(properties, provider);
        }

        private class ExternalLoginDetails
        {
            public string LoginProvider { get; set; }
            public string ProviderKey { get; set; }
            public string DefaultUserName { get; set; }
        }

        private async Task<ExternalLoginDetails> GetExternalLoginInfoAsync(string expectedXsrf)
        {
            var result = await AuthenticationManager.AuthenticateAsync(HttpContext, IdentityConstants.ExternalScheme);
            if (result == null || !result.Succeeded || result.Principal == null || result.Properties == null)
            {
                return null;
            }
            if (expectedXsrf != null)
            {
                if (!result.Properties.Items.TryGetValue(XsrfKey, out var xsrf) || xsrf != expectedXsrf)
                {
                    return null;
                }
            }
            result.Properties.Items.TryGetValue(LoginProviderKey, out var provider);
            var providerKey = result.Principal.FindFirstValue(ClaimTypes.NameIdentifier);
            if (provider == null || providerKey == null)
            {
                return null;
            }
            var name = result.Principal.FindFirstValue(ClaimTypes.Name);
            return new ExternalLoginDetails
            {
                LoginProvider = provider,
                ProviderKey = providerKey,
                DefaultUserName = name == null ? null : name.Replace(" ", "")
            };
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
        }

        private async Task<bool> HasPasswordAsync()
        {
            var user = await UserManager.FindByIdAsync(User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (user != null)
            {
                return user.PasswordHash != null;
            }
            return false;
        }

        public enum ManageMessageId
        {
            ChangePasswordSuccess,
            SetPasswordSuccess,
            RemoveLoginSuccess,
            Error
        }

        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }
        #endregion
    }
}
