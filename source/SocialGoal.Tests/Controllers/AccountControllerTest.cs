using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SocialGoal.Web.Controllers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using SocialGoal.Model.Models;
using SocialGoal.Tests.Helpers;
using SocialGoal.Data.Repository;
using Moq;
using SocialGoal.Data.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using System.IO;
using SocialGoal.Service;
using SocialGoal.Web.Mailers;
using SocialGoal.Models;
using System.Linq.Expressions;
using SocialGoal.Web.Core.Models;
using SocialGoal.Web.ViewModels;
using AutoMapper;
using System.Reflection;
namespace SocialGoal.Web.Controllers.Test
{
    [TestFixture()]
    public class AccountControllerTest
    {
        Mock<IUserRepository> userRepository;
        Mock<IUserProfileRepository> userProfileRepository;
        Mock<IFollowRequestRepository> followRequestRepository;
        Mock<IFollowUserRepository> followUserRepository;
        Mock<ISecurityTokenRepository> securityTokenRepository;
        Mock<IUnitOfWork> unitOfWork;

        Mock<IFormFile> file;
        Mock<Stream> stream;
        Mock<IWebHostEnvironment> environment;
        Mock<IAuthenticationService> authenticationService;
        IMapper mapper;

        IUserService userService;
        IUserProfileService userProfileService;
        IGoalService goalService;
        IUpdateService updateService;
        ICommentService commentService;
        IFollowRequestService followRequestService;
        IFollowUserService followUserService;
        ISecurityTokenService securityTokenService;
        IUserMailer userMailer;


        [SetUp]
        public void SetUp()
        {
            userRepository = new Mock<IUserRepository>();
            userProfileRepository = new Mock<IUserProfileRepository>();
            followRequestRepository = new Mock<IFollowRequestRepository>();
            followUserRepository = new Mock<IFollowUserRepository>();
            securityTokenRepository = new Mock<ISecurityTokenRepository>();


            unitOfWork = new Mock<IUnitOfWork>();

            userService = new UserService(userRepository.Object, unitOfWork.Object, userProfileRepository.Object);
            userProfileService = new UserProfileService(userProfileRepository.Object, unitOfWork.Object);
            followRequestService = new FollowRequestService(followRequestRepository.Object, unitOfWork.Object);
            followUserService = new FollowUserService(followUserRepository.Object, unitOfWork.Object);
            securityTokenService = new SecurityTokenService(securityTokenRepository.Object, unitOfWork.Object);
            userMailer = Mock.Of<IUserMailer>();

            file = new Mock<IFormFile>();
            stream = new Mock<Stream>();
            environment = new Mock<IWebHostEnvironment>();
            authenticationService = new Mock<IAuthenticationService>();
            mapper = ControllerTestHelper.CreateMapper();
        }

        [TearDown]
        public void TearDown()
        {
        }

        private AccountController CreateController(UserManager<ApplicationUser> userManager)
        {
            return new AccountController(userService, userProfileService, goalService, updateService, commentService, followRequestService, followUserService, securityTokenService, userManager, mapper, environment.Object);
        }

        [Test]
        public void SearchUser()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            IEnumerable<ApplicationUser> fake = new List<ApplicationUser> 
            {
             new ApplicationUser{Activated=true,Email="user1@foo.com",FirstName="user1",LastName="user1",RoleId=0},
              new ApplicationUser{Activated=true,Email="user2@foo.com",FirstName="user2",LastName="user2",RoleId=0},
              new ApplicationUser{Activated=true,Email="user3@foo.com",FirstName="user3",LastName="user3",RoleId=0},
              new ApplicationUser{Activated=true,Email="user4@foo.com",FirstName="user4",LastName="user4",RoleId=0}
          }.AsEnumerable();
            userRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(fake);
            AccountController contr = CreateController(userManager);
            IEnumerable<ApplicationUser> result = contr.SearchUser("u") as IEnumerable<ApplicationUser>;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.AreEqual(4, result.Count(), "not matching");
        }

        [Test]
        public void Image_Upload_GetView()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            userRepository.Setup(x => x.Get(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(applicationUser);
            PartialViewResult result = controller.ImageUpload() as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(UploadImageViewModel), result.ViewData.Model, "Wrong model");
            var data = result.ViewData.Model as UploadImageViewModel;
            ClassicAssert.AreEqual(null, data.LocalPath, "not matching");
        }

        [Test]
        public async Task Upload_Image_Post()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            UploadImageViewModel image = new UploadImageViewModel()
            {
                IsFile = true,
                UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec",
                LocalPath = "dddd"
            };
            AccountController controller = CreateController(userManager);
            ViewResult result = await controller.UploadImage(image) as ViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(UploadImageViewModel), result.ViewData.Model, "WrongType");
            ClassicAssert.AreEqual("ImageUpload", result.ViewName);
        }

        [Test]
        public void UserProfile()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            userRepository.Setup(x => x.Get(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(applicationUser);
            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            UserProfile prfil = new UserProfile()
            {
                FirstName="Adarsh",
                LastName="Vikraman",
                DateOfBirth = DateTime.Now,
                Gender = true,
                Address = "a",
                City = "a",
                State = "a",
                Country = "a",
                ZipCode = 2344545,
                ContactNo = 1223344556,
                UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec"
            };
            userProfileRepository.Setup(x => x.Get(It.IsAny<Expression<Func<UserProfile, bool>>>())).Returns(prfil);
            IEnumerable<FollowRequest> fake = new List<FollowRequest> {
            new FollowRequest { FollowRequestId =1, FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec", ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ed"},
            new FollowRequest { FollowRequestId =2, FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec", ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ee"},
            };
            followRequestRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<FollowRequest, bool>>>())).Returns(fake);
            IEnumerable<FollowUser> fakeuser = new List<FollowUser> {
            new FollowUser {FollowUserId =1, Accepted = false,FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec", ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ed"},
            new FollowUser {FollowUserId =2, Accepted = false,FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec", ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ee" },           
            };
            followUserRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<FollowUser, bool>>>())).Returns(fakeuser);
            ViewResult result = controller.UserProfile("402bd590-fdc7-49ad-9728-40efbfe512ec") as ViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(UserProfileViewModel), result.ViewData.Model, "WrongType");
            var data = result.ViewData.Model as UserProfileViewModel;
            ClassicAssert.AreEqual("adarsh", data.UserName);
        }

        [Test]
        public void Edit_Basic_Info()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            UserProfile userProfile = new UserProfile()
            {
                UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec",
                FirstName = "Adarsh",
                LastName = "Vikraman",
                Email = "adarsh@foo.com",
            };
            userProfileRepository.Setup(x => x.Get(It.IsAny<Expression<Func<UserProfile, bool>>>())).Returns(userProfile);
            PartialViewResult result = controller.EditBasicInfo() as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(UserProfileFormModel), result.ViewData.Model, "WrongType");
            var data = result.ViewData.Model as UserProfileFormModel;
            ClassicAssert.AreEqual("adarsh@foo.com", data.Email);
        }

        [Test]
        public void Edit_Personal_Info()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            UserProfile grpuser = new UserProfile()
            {
                UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec",
                Address = "t",
                City = "t",
                State = "adarsh@foo.com",
            };
            userProfileRepository.Setup(x => x.Get(It.IsAny<Expression<Func<UserProfile, bool>>>())).Returns(grpuser);

            PartialViewResult result = controller.EditPersonalInfo() as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(UserProfileFormModel), result.ViewData.Model, "WrongType");
            var data = result.ViewData.Model as UserProfileFormModel;
            ClassicAssert.AreEqual("t", data.Address);
        }

        [Test]
        public void Editprofile_Post()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            ApplicationUser applicationUser = getApplicationUser();
            userRepository.Setup(x => x.Get(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(applicationUser);
            UserProfileFormModel profile = new UserProfileFormModel();

            profile.FirstName ="adarsh";

            AccountController contr = CreateController(userManager);
            var result = contr.EditProfile(profile) as RedirectToActionResult;

            ClassicAssert.AreEqual("UserProfile", result.ActionName);
        }

        [Test]
        public void Follow_Request()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();

            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);

            userRepository.Setup(x => x.Get(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(applicationUser);

            var result = controller.FollowRequest("402bd590-fdc7-49ad-9728-40efbfe512ec") as RedirectToActionResult;
            ClassicAssert.AreEqual("UserProfile", result.ActionName);
        }

        [Test]
        public void Accept_Request()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            ApplicationUser applicationUser = getApplicationUser();
            userRepository.Setup(x => x.Get(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(applicationUser);
            AccountController contr = CreateController(userManager);
            var result = contr.AcceptRequest("402bd590-fdc7-49ad-9728-40efbfe512ed","402bd590-fdc7-49ad-9728-40efbfe512ec") as RedirectToActionResult;
            ClassicAssert.AreEqual("Index", result.ActionName);

        }

        [Test]
        public void Delete_Follow_Request()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            FollowRequest request = new FollowRequest()
            {
                FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec",
                ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ed",

            };
            followRequestRepository.Setup(x => x.Get(It.IsAny<Expression<Func<FollowRequest, bool>>>())).Returns(request);
            AccountController contr = CreateController(userManager);
            var result = contr.RejectRequest("402bd590-fdc7-49ad-9728-40efbfe512ed","402bd590-fdc7-49ad-9728-40efbfe512ec") as RedirectToActionResult;
            ClassicAssert.AreEqual("Index", result.ActionName);
        }
        [Test]
        public void UnFollow()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();

            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);

            FollowUser flwuser = new FollowUser()
            {
                FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec",
                ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ed",

            };
            followUserRepository.Setup(x => x.Get(It.IsAny<Expression<Func<FollowUser, bool>>>())).Returns(flwuser);

            var result = controller.Unfollow("402bd590-fdc7-49ad-9728-40efbfe512ed") as RedirectToActionResult;
            ClassicAssert.AreEqual("UserProfile", result.ActionName);
        }

        [Test]
        public void Followers_List()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();

            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);

            IEnumerable<FollowUser> fakeuser = new List<FollowUser> {
            new FollowUser {FollowUserId =1, Accepted = false,FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ed", ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec",},
            new FollowUser {FollowUserId =2, Accepted = false,FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ee", ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec" },

            };
            followUserRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<FollowUser, bool>>>())).Returns(fakeuser);

            ViewResult result = controller.Followers() as ViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(IEnumerable<FollowersViewModel>), result.ViewData.Model, "WrongType");
            var data = result.ViewData.Model as IEnumerable<FollowersViewModel>;
            ClassicAssert.AreEqual(2, data.Count());
        }


        [Test]
        public void Followings_list()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();

            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);

            IEnumerable<FollowUser> fakeuser = new List<FollowUser> {
            new FollowUser {FollowUserId =1, Accepted = false,FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec", ToUserId ="402bd590-fdc7-49ad-9728-40efbfe512ed",},
            new FollowUser {FollowUserId =2, Accepted = false,FromUserId = "402bd590-fdc7-49ad-9728-40efbfe512ec", ToUserId = "402bd590-fdc7-49ad-9728-40efbfe512ee" },

            };
            followUserRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<FollowUser, bool>>>())).Returns(fakeuser);

            ViewResult result = controller.Followings() as ViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(IEnumerable<FollowingViewModel>), result.ViewData.Model, "WrongType");
            var data = result.ViewData.Model as IEnumerable<FollowingViewModel>;
            ClassicAssert.AreEqual(2, data.Count());
        }

        [Test]
        public void Login_Get_View_If_Guid_Is_Null()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            Guid goalIdToken = Guid.NewGuid();
            AccountController controller = CreateController(userManager);
            var httpContext = ControllerTestHelper.SetContext(controller);
            httpContext.Request.QueryString = new QueryString();
            ViewResult rslt = controller.Login("abcd") as ViewResult;
            ClassicAssert.IsNotNull(rslt);

        }

        [Test]
        public void Login_Get_View_If_Guid_Is_NotNull()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            //mocking QueryString
            Guid goalIdToken = Guid.NewGuid();
            AccountController controller = CreateController(userManager);
            var httpContext = ControllerTestHelper.SetContext(controller);
            httpContext.Request.QueryString = new QueryString("?guid=got_value");

            ViewResult rslt = controller.Login("abcd") as ViewResult;
            ClassicAssert.IsNotNull(rslt);
        }

        [Test()]
        public async Task LoginTest()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());

            AccountController controller = CreateController(userManager);
            ControllerTestHelper.SetContext(controller);
            controller.AuthenticationManager = authenticationService.Object;
            ApplicationUser applicationUser = getApplicationUser();
            await userManager.CreateAsync(applicationUser, "123456");
            var result = await controller.Login(new LoginViewModel { Email = "adarsh", Password = "123456", RememberMe = false }, "abcd");
            ClassicAssert.IsNotNull(result);
            var addedUser = await userManager.FindByNameAsync("adarsh");
            ClassicAssert.IsNotNull(addedUser);
            ClassicAssert.AreEqual("adarsh", addedUser.UserName);
        }

        [Test]
        public async Task LogOff()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            AccountController controller = CreateController(userManager);
            controller.AuthenticationManager = authenticationService.Object;
            ControllerTestHelper.SetContext(controller);

            var result = (await controller.LogOff()) as RedirectToActionResult;
            ClassicAssert.AreEqual("Index", result.ActionName);
        }

        [Test]
        public void Register_Get_Returns_View()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            AccountController controller = CreateController(userManager);
            ViewResult rslt = controller.Register() as ViewResult;
            ClassicAssert.IsNotNull(rslt);
        }

        [Test()]
        public async Task RegisterTest()
        {
            var userManager = ControllerTestHelper.CreateUserManager(new TestUserStore());
            AccountController controller = CreateController(userManager);
            controller.AuthenticationManager = authenticationService.Object;
            ControllerTestHelper.SetContext(controller);
            var result =
                await controller.Register(new RegisterViewModel
                {
                    UserName = "adarsh",
                    Password = "123456",
                    ConfirmPassword = "123456"
                });
            ClassicAssert.IsNotNull(result);
            var addedUser = await userManager.FindByNameAsync("adarsh");
            ClassicAssert.IsNotNull(addedUser);
            ClassicAssert.AreEqual("adarsh", addedUser.UserName);
        }

         public ApplicationUser getApplicationUser()
        {
          ApplicationUser applicationUser = new ApplicationUser()
            {
                Activated = true,
                Email = "adarsh@foo.com",
                FirstName = "Adarsh",
                LastName = "Vikraman",
                UserName = "adarsh",
                RoleId = 0,
                Id = "402bd590-fdc7-49ad-9728-40efbfe512ec",
                DateCreated = DateTime.Now,
                LastLoginTime = DateTime.Now,
                ProfilePicUrl = null,
            };
          return applicationUser;
        }
    }
}
