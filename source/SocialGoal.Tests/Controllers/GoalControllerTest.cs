using System;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SocialGoal.Data.Repository;
using SocialGoal.Data.Infrastructure;
using SocialGoal.Model.Models;
using SocialGoal.Service;
using SocialGoal.Web.Core;
using SocialGoal.Web.ViewModels;
using SocialGoal.Web.Core.Extensions;
using SocialGoal.Web.Controllers;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using AutoMapper;
using Moq;
using System.Security;
using System.Threading;
using SocialGoal.Web.Core.Models;
using System.Linq.Expressions;
using SocialGoal.Web.Mailers;
using SocialGoal.Tests.Helpers;


namespace SocialGoal.Tests.Controllers
{
    [TestFixture]
    public class GoalControllerTest
    {
        Mock<IGoalRepository> goalRepository;
        Mock<IFollowUserRepository> followuserRepository;
        Mock<ISupportRepository> supportRepository;
        Mock<IGoalStatusRepository> goalStatusRepository;
        Mock<IFocusRepository> focusRepository;
        Mock<IMetricRepository> metricRepository;
        Mock<IUpdateRepository> updateRepository;
        Mock<IUserRepository> userRepository;
        Mock<ISupportRepository> supportrepository;
        Mock<ISupportInvitationRepository> supportInvitationrepository;
        Mock<ICommentRepository> commentRepository;
        Mock<ICommentUserRepository> commentUserRepository;
        Mock<ISecurityTokenRepository> securityTokenrepository;
        Mock<IUserProfileRepository> userProfileRepository;
        Mock<IUpdateSupportRepository> updateSupportRepository;


        IGoalService goalService;
        IFollowUserService followUserService;
        IMetricService metricService;
        IFocusService focusService;
        IUpdateService updateService;
        ISupportService supportService;
        ICommentService commentService;
        ISecurityTokenService securityTokenService;
        IGoalStatusService goalStatusService;
        IUserService userService;
        ICommentUserService commentUserService;
        ISupportInvitationService supportInvitationService;
        IUserProfileService userProfileService;
        IUpdateSupportService updateSupportService;

        Mock<IUnitOfWork> unitOfWork;
        Mock<IUserMailer> userMailer;


        //Mock<>
        [SetUp]
        public void SetUp()
        {
            goalRepository = new Mock<IGoalRepository>();
            followuserRepository = new Mock<IFollowUserRepository>();
            supportRepository = new Mock<ISupportRepository>();
            goalStatusRepository = new Mock<IGoalStatusRepository>();
            focusRepository = new Mock<IFocusRepository>();
            metricRepository = new Mock<IMetricRepository>();
            updateRepository = new Mock<IUpdateRepository>();
            userRepository = new Mock<IUserRepository>();
            supportrepository = new Mock<ISupportRepository>();
            supportInvitationrepository = new Mock<ISupportInvitationRepository>();
            commentRepository = new Mock<ICommentRepository>();
            commentUserRepository = new Mock<ICommentUserRepository>();
            securityTokenrepository = new Mock<ISecurityTokenRepository>();
            userProfileRepository = new Mock<IUserProfileRepository>();
            updateSupportRepository = new Mock<IUpdateSupportRepository>();

            userMailer = new Mock<IUserMailer>();
            unitOfWork = new Mock<IUnitOfWork>();

            goalService = new GoalService(goalRepository.Object, followuserRepository.Object, unitOfWork.Object);
            supportService = new SupportService(supportRepository.Object, followuserRepository.Object, unitOfWork.Object);
            goalStatusService = new GoalStatusService(goalStatusRepository.Object, unitOfWork.Object);
            focusService = new FocusService(focusRepository.Object, unitOfWork.Object);
            metricService = new MetricService(metricRepository.Object, unitOfWork.Object);
            updateService = new UpdateService(updateRepository.Object, goalRepository.Object, unitOfWork.Object, followuserRepository.Object);
            userService = new UserService(userRepository.Object, unitOfWork.Object, userProfileRepository.Object);
            supportService = new SupportService(supportrepository.Object, followuserRepository.Object, unitOfWork.Object);
            supportInvitationService = new SupportInvitationService(supportInvitationrepository.Object, unitOfWork.Object);
            commentService = new CommentService(commentRepository.Object, commentUserRepository.Object, unitOfWork.Object, followuserRepository.Object);
            commentUserService = new CommentUserService(commentUserRepository.Object, userRepository.Object, unitOfWork.Object);
            securityTokenService = new SecurityTokenService(securityTokenrepository.Object, unitOfWork.Object);
            userProfileService = new UserProfileService(userProfileRepository.Object, unitOfWork.Object);
            updateSupportService = new UpdateSupportService(updateSupportRepository.Object, unitOfWork.Object);

        }



        [Test]
        public void Index()
        {

            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            Goal goal = new Goal()
            {
                GoalId = 1,
                GoalName = "t",
                GoalStatusId = 1,
                Desc = "x",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1)

            };
            goalRepository.Setup(x => x.GetById(1)).Returns(goal);
            IEnumerable<GoalStatus> fake = new List<GoalStatus> {
            new GoalStatus { GoalStatusId =1, GoalStatusType ="Inprogress"},
            new GoalStatus { GoalStatusId =2, GoalStatusType ="OnHold"},
         
          }.AsEnumerable();
            goalStatusRepository.Setup(x => x.GetAll()).Returns(fake);


            ViewResult result = controller.Index(1) as ViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(GoalViewModel), result.ViewData.Model, "WrongType");
            var data = result.ViewData.Model as GoalViewModel;
            ClassicAssert.AreEqual("t", data.GoalName);
        }

        [Test]
        public void MyGoal_Test()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            IEnumerable<Goal> fake = new List<Goal> 
            {
            new Goal { GoalId=1,GoalName="Test1"},
            new Goal { GoalId=2,GoalName="Test2"},
            new Goal { GoalId=3,GoalName="Test3"},
            new Goal { GoalId=4,GoalName="Test4"},           
         
          }.AsEnumerable();
            goalRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Goal, bool>>>())).Returns(fake);


            ViewResult result = controller.MyGoal() as ViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(IEnumerable<GoalViewModel>), result.ViewData.Model, "Wrong model");
            var data = result.ViewData.Model as IEnumerable<GoalViewModel>;
            ClassicAssert.AreEqual(4, data.Count(), "not matching");
        }


        [Test]
        public void Create_Goal_Get_ReturnsView()
        {

            IEnumerable<Focus> fakeFocus = new List<Focus> 
            {
            new Focus { FocusId = 1, FocusName="Test1",GroupId = 1},
             new Focus { FocusId = 2, FocusName="Test2",GroupId = 1},
            new Focus { FocusId = 3, FocusName="Test3",GroupId = 1}
          }.AsEnumerable();
            focusRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Focus, bool>>>())).Returns(fakeFocus);

            IEnumerable<Metric> fakeMatrices = new List<Metric> 
            {
                new Metric{MetricId=1, Type="Test1"},
                new Metric{MetricId=2,Type="Test2"},
                new Metric{MetricId=3,Type="Test3"}
            }.AsEnumerable();

            metricRepository.Setup(x => x.GetAll()).Returns(fakeMatrices);
            GoalFormModel goal = new GoalFormModel();
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            PartialViewResult result = controller.Create() as PartialViewResult;
            ClassicAssert.IsNotNull(result, "View Result is null");
            ClassicAssert.IsInstanceOf(typeof(GoalFormModel),
                result.ViewData.Model, "Wrong View Model");


        }
        [Test]
        public void Create_Goal()
        {
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            // Act


            GoalFormModel goal = new GoalFormModel()
            {
                GoalName = "t",

                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Desc = "t",

                UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec",


            };
            var result = (RedirectToActionResult)controller.Create(goal);
            ClassicAssert.AreEqual("Index", result.ActionName);


        }
        [Test]
        public void Edit_Goal_Get_View()
        {

            Goal goal = new Goal()
            {
                GoalId = 1,
                GoalName = "t",
                Desc = "t",
                GoalStatusId = 1,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
            };
            goalRepository.Setup(x => x.GetById(1)).Returns(goal);
            IEnumerable<Focus> fakeFocus = new List<Focus> 
            {
            new Focus { FocusId = 1, FocusName="Test1",GroupId = 1},
             new Focus { FocusId = 2, FocusName="Test2",GroupId = 1},
            new Focus { FocusId = 3, FocusName="Test3",GroupId = 1}
          }.AsEnumerable();
            focusRepository.Setup(x => x.GetMany(p => p.GroupId.Equals(1))).Returns(fakeFocus);

            IEnumerable<Metric> fakeMatrices = new List<Metric> 
            {
                new Metric{MetricId=1, Type="Test1"},
                new Metric{MetricId=2,Type="Test2"},
                new Metric{MetricId=3,Type="Test3"}
            }.AsEnumerable();

            metricRepository.Setup(x => x.GetAll()).Returns(fakeMatrices);

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            ViewResult result = controller.Edit(1) as ViewResult;
            ClassicAssert.IsNotNull(result, "View Result is null");
            ClassicAssert.IsInstanceOf(typeof(GoalFormModel),
                result.ViewData.Model, "Wrong View Model");
            var data = result.ViewData.Model as GoalFormModel;
            ClassicAssert.AreEqual("t", data.Desc);
        }

        [Test]
        public void Edit_Goal_Post()
        {

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);



            GoalFormModel goal = new GoalFormModel()
            {
                GoalName = "t",
                GoalId = 1,
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                Desc = "t",
                UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec"

            };
            var result = (RedirectToActionResult)controller.Edit(goal);
            ClassicAssert.AreEqual("Index", result.ActionName);



        }

        [Test]
        public void Goal_Status_Post_Test()
        {
            GoalStatus status = new GoalStatus()
            {
                GoalStatusId = 1,
                GoalStatusType = "InProgress"
            };
            Goal goal = new Goal()
            {
                GoalId = 1,
                GoalStatus = status,
                GoalStatusId = 1
            };
            goalRepository.Setup(x => x.GetById(1)).Returns(goal);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            string result = controller.GoalStatus(1, 1) as string;
            ClassicAssert.AreEqual("InProgress", result);
        }

        [Test]
        public void Delete_Goal_Get_ReturnsView()
        {


            Goal fake = new Goal()
            {
                GoalId = 1,
                GoalName = "test",
                Desc = "test",
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddDays(1),
                GoalStatusId = 1,


            };


            goalRepository.Setup(x => x.GetById(1)).Returns(fake);

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            ViewResult result = controller.Delete(1) as ViewResult;
            ClassicAssert.IsNotNull(result, "View Result is null");
            ClassicAssert.IsInstanceOf(typeof(Goal),
                 result.ViewData.Model, "Wrong View Model");
            var group = result.ViewData.Model as Goal;
            ClassicAssert.AreEqual("test", group.Desc, "Got wrong Focus Description");

        }

        [Test]
        public void Delete_Goal_Post()
        {

            Goal goal = new Goal()
            {
                GoalId = 1,
                GoalName = "t",
                Desc = "t"

            };
            goalRepository.Setup(x => x.GetById(1)).Returns(goal);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            var result = controller.DeleteConfirmed(1) as RedirectToActionResult;
            ClassicAssert.AreEqual("Index", result.ActionName);

        }

        [Test]
        public void MyGoals_test()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            IEnumerable<Goal> fake = new List<Goal> 
            {
            new Goal { GoalId=1,GoalName="Test1",UserId ="402bd590-fdc7-49ad-9728-40efbfe512ec",},
            new Goal { GoalId=2,GoalName="Test2",UserId ="402bd590-fdc7-49ad-9728-40efbfe512ec",},
            new Goal { GoalId=3,GoalName="Test3",UserId ="402bd590-fdc7-49ad-9728-40efbfe512ec",},
            new Goal { GoalId=4,GoalName="Test4",UserId ="402bd590-fdc7-49ad-9728-40efbfe512ec",}          
         
          }.AsEnumerable();
            goalRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Goal, bool>>>())).Returns(fake);

            PartialViewResult result = controller.MyGoals() as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(IEnumerable<Goal>),
                result.ViewData.Model, "Wrong View Model");


        }
        [Test]
        public void Goals_Following_Test()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);


            PartialViewResult result = controller.GoalsFollowing() as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(IEnumerable<Goal>), result.ViewData.Model, "Wrong View Model");
        }

        [Test]
        public void Display_Updates_Test()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            Metric fakeMetric = new Metric()
            {
                MetricId = 1,
                Type = "%"
            };
            Goal goal = new Goal()
            {
                Metric = fakeMetric,
                Target = 100
            };
            goalRepository.Setup(x => x.GetById(2)).Returns(goal);


            IEnumerable<Update> updt = new List<Update> {            
            new Update { UpdateId =1, Updatemsg = "t1", GoalId = 1},
             new Update { UpdateId =2, Updatemsg = "t2", GoalId=2 },
              new Update { UpdateId =3, Updatemsg = "t3",GoalId=2},
            
          }.AsEnumerable();
            updateRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Update, bool>>>())).Returns(updt);
            //GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            PartialViewResult rslt = controller.DisplayUpdates(2) as PartialViewResult;
            ClassicAssert.IsNotNull(rslt);
            ClassicAssert.IsInstanceOf(typeof(UpdateListViewModel),
           rslt.ViewData.Model, "Wrong View Model");


        }
        [Test]
        public void Supporters_List_Test()
        {
            IEnumerable<ApplicationUser> fakeUser = new List<ApplicationUser> {            
              new ApplicationUser{Activated=true,Email="user1@foo.com",FirstName="user1",LastName="user1",RoleId=0},
              new ApplicationUser{Activated=true,Email="user2@foo.com",FirstName="user2",LastName="user2",RoleId=0},
              new ApplicationUser{Activated=true,Email="user3@foo.com",FirstName="user3",LastName="user3",RoleId=0},
              new ApplicationUser{Activated=true,Email="user4@foo.com",FirstName="user4",LastName="user4",RoleId=0}
          }.AsEnumerable();
            userRepository.Setup(x => x.GetAll()).Returns(fakeUser);
            IEnumerable<Support> fake = new List<Support> {            
            new Support { SupportId =1, GoalId = 1, UserId ="402bd590-fdc7-49ad-9728-40efbfe512ec"},
            new Support { SupportId =2, GoalId = 1, UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec"},
            new Support { SupportId =3, GoalId = 1, UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec"},
            new Support { SupportId =4, GoalId = 1, UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec"},
          
          }.AsEnumerable();
            supportRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Support, bool>>>())).Returns(fake);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            ViewResult result = controller.Supporters(1) as ViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(GoalSupporterViewModel), result.ViewData.Model, "Wrong View Model");

        }
        [Test]
        public void Save_Update_Post()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            //GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            Metric fakeMetric = new Metric()
            {
                MetricId = 1,
                Type = "%"
            };
            Goal goal = new Goal()
            {
                Metric = fakeMetric,
                Target = 100,
                GoalId = 1
            };
            goalRepository.Setup(x => x.GetById(1)).Returns(goal);


            IEnumerable<Update> updt = new List<Update> {            
            new Update { UpdateId =1, Updatemsg = "t1",GoalId =1,status=5},
             new Update { UpdateId =2, Updatemsg = "t2",GoalId =1,status=6},
              new Update { UpdateId =3, Updatemsg = "t3",GoalId =2,status=2},
            
          }.AsEnumerable();

            updateRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Update, bool>>>())).Returns(updt);
            UpdateFormModel mock = new UpdateFormModel();
            mock.Updatemsg = "mock";
            mock.GoalId = 1;
            mock.status=9;
            PartialViewResult result = controller.SaveUpdate(mock) as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(UpdateListViewModel), result.ViewData.Model, "Wrong View Model");
        }
        [Test]
        public void Save_Update_Update_Mandatory_Test()
        {
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            // The MVC pipeline doesn't run, so binding and validation don't run. 
            controller.ModelState.AddModelError("", "mock error message");
            UpdateFormModel update = new UpdateFormModel();
            update.Updatemsg = string.Empty;
            var result = controller.SaveUpdate(update) as RedirectToActionResult;

            ClassicAssert.IsNull(result);
        }

        [Test]
        public void Invite_User()
        {

            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();

            userRepository.Setup(x => x.Get(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(applicationUser);

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);



            var userId = "402bd590-fdc7-49ad-9728-40efbfe512ec";
            var id = 1;
            PartialViewResult rslt = controller.InviteUser(id, userId) as PartialViewResult;
            ClassicAssert.IsNotNull(rslt);
            ClassicAssert.IsInstanceOf(typeof(ApplicationUser),
              rslt.ViewData.Model, "Wrong View Model");
            var userView = rslt.ViewData.Model as ApplicationUser;
            ClassicAssert.AreEqual("adarsh@foo.com", userView.Email);

        }

        [Test]
        public void DisplayComments()
        {
            IEnumerable<Comment> cmnt = new List<Comment> {            

            new Comment { CommentId =1, UpdateId = 1,CommentText="x"},
            new Comment { CommentId =2, UpdateId = 1,CommentText="y"},
            new Comment { CommentId =3, UpdateId = 1,CommentText="z"},
             
            
          }.AsEnumerable();

            commentRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Comment, bool>>>())).Returns(cmnt);
            CommentUser cmtuser = new CommentUser()
            {
                CommentId = 1,
                UserId = "402bd590-fdc7-49ad-9728-40efbfe512ec",
                CommentUserId = 1
            };
            commentUserRepository.Setup(x => x.Get(It.IsAny<Expression<Func<CommentUser, bool>>>())).Returns(cmtuser);
            ApplicationUser applicationUser = getApplicationUser();
            userRepository.Setup(x => x.GetById("402bd590-fdc7-49ad-9728-40efbfe512ec")).Returns(applicationUser);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            PartialViewResult rslt = controller.DisplayComments(1) as PartialViewResult;
            ClassicAssert.IsNotNull(rslt, "View Result is null");
            ClassicAssert.IsInstanceOf(typeof(IEnumerable<CommentsViewModel>),
             rslt.ViewData.Model, "Wrong View Model");
            var cmntsView = rslt.ViewData.Model as IEnumerable<CommentsViewModel>;
            ClassicAssert.AreEqual(3, cmntsView.Count(), "Got wrong number of Comments");
        }
        [Test]
        public void SaveComment()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);

            // Act          
            CommentFormModel Cmnt = new CommentFormModel();
            Cmnt.CommentText = "Mock";
            var result = controller.SaveComment(Cmnt) as RedirectToActionResult;
            // Assert 
            ClassicAssert.AreEqual("DisplayComments", result.ActionName);
        }

        [Test]
        public void Display_Comment_Count_Test()
        {
            IEnumerable<Comment> cmnt = new List<Comment> {            

            new Comment { CommentId =1, UpdateId = 1,CommentText="x"},
            new Comment { CommentId =2, UpdateId = 1,CommentText="y"},
            new Comment { CommentId =3, UpdateId = 1,CommentText="z"},
             
            
          }.AsEnumerable();

            commentRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Comment, bool>>>())).Returns(cmnt);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            JsonResult count = controller.DisplayCommentCount(1) as JsonResult;
            ClassicAssert.IsNotNull(count);
            ClassicAssert.AreEqual(3, count.Value);

        }

        [Test]
        public void SearchGoalSearch_User_Which_Support_The_Goal()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            IEnumerable<ApplicationUser> fakeUser = new List<ApplicationUser> {            
          new ApplicationUser{Activated=true,Email="user1@foo.com",FirstName="user1",LastName="user1",RoleId=0},
              new ApplicationUser{Activated=true,Email="user2@foo.com",FirstName="user2",LastName="user2",RoleId=0},
              new ApplicationUser{Activated=true,Email="user3@foo.com",FirstName="user3",LastName="user3",RoleId=0},
              new ApplicationUser{Activated=true,Email="user4@foo.com",FirstName="user4",LastName="user4",RoleId=0}
          }.AsEnumerable();
            userRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(fakeUser);


            var searchString = "e";
            JsonResult result = controller.SearchUser(searchString, 1);
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(JsonResult), result);

        }

        [Test]
        public void Create_Support_Test()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);

            //Act
            var rslt = controller.SupportGoalNow(1) as RedirectToActionResult;
            ClassicAssert.AreEqual("Index", rslt.ActionName);
        }
        [Test]
        public void Support_Invite_View_Returns_Test()
        {
            Goal goal = new Goal()
            {
                GoalStatusId = 1,
                GoalId = 1
            };
            goalRepository.Setup(x => x.GetById(1)).Returns(goal);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            PartialViewResult result = controller.SupportInvitation(1) as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(Goal),
           result.ViewData.Model, "Wrong View Model");

        }

        [Test]
        public async Task Invite_Email_Post()
        {

            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();
            userRepository.Setup(x => x.Get(It.IsAny<Expression<Func<ApplicationUser, bool>>>())).Returns(applicationUser);

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);

            string email = "a@gmail.com";

            userMailer.Setup(x => x.SupportAsync(email, It.IsAny<Guid>())).Returns(Task.CompletedTask);

            InviteEmailFormModel inviteEmail = new InviteEmailFormModel();
            inviteEmail.Email = "a@gmail.com";
            inviteEmail.GrouporGoalId = 1;
            string result = await controller.InviteEmail(inviteEmail);
            ClassicAssert.IsNotNull(result);
            userMailer.Verify(x => x.SupportAsync(email, It.IsAny<Guid>()), Times.Once());
        }


        [Test]
        public void Get_GoalReport_Test()
        {
            Goal goal = new Goal()
            {
                GoalStatusId = 1,
                GoalId = 1
            };
            goalRepository.Setup(x => x.GetById(1)).Returns(goal);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            JsonResult reslt = controller.GetGoalReport(1) as JsonResult;
            ClassicAssert.IsNotNull(reslt);

        }


        [Test]
        public void ListOfGoals()
        {
            // Arrange      
            IEnumerable<Goal> fake = new List<Goal> {
            new Goal { GoalName = "Test1", Desc="Test1Desc"},
            new Goal { GoalName = "Test2", Desc="Test2Desc"},
          
          }.AsEnumerable();
            goalRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Goal, bool>>>())).Returns(fake);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            // Act
            ViewResult result = controller.ListOfGoals() as ViewResult;
            // Assert
            ClassicAssert.IsNotNull(result, "View Result is null");
            ClassicAssert.IsInstanceOf(typeof(IEnumerable<Goal>), result.ViewData.Model, "Wrong View Model");
            var gol = result.ViewData.Model as IEnumerable<Goal>;
            ClassicAssert.AreEqual(2, gol.Count(), "Got wrong number of Goals");
        }

        [Test]
        public void Goals_List()
        {
            IEnumerable<Goal> fake = new List<Goal> {
            new Goal { GoalName = "Test1", Desc="Test1Desc"},
            new Goal { GoalName = "Test2", Desc="Test2Desc"},
          
          }.AsEnumerable();
            goalRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Goal, bool>>>())).Returns(fake);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            PartialViewResult result = controller.Goalslist(0, 0) as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(IEnumerable<Goal>), result.ViewData.Model, "Wrong View Model");
            var gol = result.ViewData.Model as IEnumerable<Goal>;
            ClassicAssert.AreEqual(2, gol.Count(), "Got wrong number of Goals");
        }

        [Test]
        public void Edit_Update_Get_View()
        {

            Update update = new Update()
            {
                UpdateId = 1,
                Updatemsg = "abc",
                GoalId = 1,

            };
            updateRepository.Setup(x => x.GetById(1)).Returns(update);

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            PartialViewResult result = controller.EditUpdate(1) as PartialViewResult;
            ClassicAssert.IsNotNull(result, "View Result is null");
            ClassicAssert.IsInstanceOf(typeof(UpdateFormModel),
                result.ViewData.Model, "Wrong View Model");
            var data = result.ViewData.Model as UpdateFormModel;
            ClassicAssert.AreEqual("abc", data.Updatemsg);
        }


        [Test]
        public void Edit_Update_Post()
        {
            MemoryUser user = new MemoryUser("adarsh");
            ApplicationUser applicationUser = getApplicationUser();

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            ControllerTestHelper.SetContext(controller, user.Id, user.UserName);
            //GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);

            Metric fakeMetric = new Metric()
            {
                MetricId = 1,
                Type = "%"
            };
            Goal goal = new Goal()
            {
                Metric = fakeMetric,
                Target = 100,
                GoalId = 1
            };
            goalRepository.Setup(x => x.GetById(1)).Returns(goal);


            IEnumerable<Update> updt = new List<Update> {            
            new Update { UpdateId =1, Updatemsg = "t1",GoalId =1},
             new Update { UpdateId =2, Updatemsg = "t2",GoalId =1},
              new Update { UpdateId =3, Updatemsg = "t3",GoalId =2},
            
          }.AsEnumerable();
            updateRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<Update, bool>>>())).Returns(updt);
            UpdateFormModel mock = new UpdateFormModel();
            mock.Updatemsg = "mock";
            mock.GoalId = 1;
            mock.status = 34;
            PartialViewResult result = controller.EditUpdate(mock) as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(UpdateListViewModel),
            result.ViewData.Model, "Wrong View Model");
        }

        [Test]
        public void Delete_Update_Get_ReturnsView()
        {

            Update update = new Update()
            {
                UpdateId = 1,
                Updatemsg = "abc",
                GoalId = 1,

            };
            updateRepository.Setup(x => x.GetById(1)).Returns(update);

            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            PartialViewResult result = controller.DeleteUpdate(1) as PartialViewResult;
            ClassicAssert.IsNotNull(result, "View Result is null");
            ClassicAssert.IsInstanceOf(typeof(Update),
                 result.ViewData.Model, "Wrong View Model");
            var group = result.ViewData.Model as Update;
            ClassicAssert.AreEqual("abc", group.Updatemsg, "Got wrong message");

        }

        [Test]
        public void Delete_Update_Post()
        {

            Update update = new Update()
            {
                UpdateId = 1,
                Updatemsg = "abc",
                GoalId = 1,

            };
            updateRepository.Setup(x => x.GetById(1)).Returns(update);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            var result = controller.DeleteConfirmedUpdate(1) as RedirectToActionResult;
            ClassicAssert.AreEqual("Index", result.ActionName);

        }

        [Test]
        public void Update_Supporters_Count()
        {
            IEnumerable<UpdateSupport> updtsprt = new List<UpdateSupport> {            

            new UpdateSupport { UpdateSupportId =1, UpdateId = 1,UserId =  "402bd590-fdc7-49ad-9728-40efbfe512ec"},
            new UpdateSupport { UpdateSupportId =1, UpdateId = 1,UserId =  "402bd590-fdc7-49ad-9728-40efbfe512ec"},
            new UpdateSupport { UpdateSupportId =1, UpdateId = 1,UserId =  "402bd590-fdc7-49ad-9728-40efbfe512ec"},
          
             
            
          }.AsEnumerable();

            updateSupportRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<UpdateSupport, bool>>>())).Returns(updtsprt);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            int count = controller.NoOfSupports(1);
            ClassicAssert.IsNotNull(count);
            ClassicAssert.AreEqual("3", count.ToString());

        }

        [Test]
        public void Display_Update_Supporters_Count()
        {
            IEnumerable<UpdateSupport> updtsprt = new List<UpdateSupport> {            

            new UpdateSupport { UpdateSupportId =1, UpdateId = 1,UserId =  "402bd590-fdc7-49ad-9728-40efbfe512ec"},
            new UpdateSupport { UpdateSupportId =1, UpdateId = 1,UserId =  "402bd590-fdc7-49ad-9728-40efbfe512ed"},
            new UpdateSupport { UpdateSupportId =1, UpdateId = 1,UserId =  "402bd590-fdc7-49ad-9728-40efbfe512ef"},
          
             
            
          }.AsEnumerable();

            updateSupportRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<UpdateSupport, bool>>>())).Returns(updtsprt);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            JsonResult count = controller.DisplayUpdateSupportCount(1) as JsonResult;
            ClassicAssert.IsNotNull(count);
            ClassicAssert.AreEqual(3, count.Value);

        }

        [Test]
        public void Supporters_Of_Updates_List()
        {
            IEnumerable<ApplicationUser> fakeUser = new List<ApplicationUser> {            
            new ApplicationUser{Activated=true,Email="user1@foo.com",FirstName="user1",LastName="user1",RoleId=0},
              new ApplicationUser{Activated=true,Email="user2@foo.com",FirstName="user2",LastName="user2",RoleId=0},
              new ApplicationUser{Activated=true,Email="user3@foo.com",FirstName="user3",LastName="user3",RoleId=0},
              new ApplicationUser{Activated=true,Email="user4@foo.com",FirstName="user4",LastName="user4",RoleId=0}
          }.AsEnumerable();
            userRepository.Setup(x => x.GetAll()).Returns(fakeUser);
            IEnumerable<UpdateSupport> fake = new List<UpdateSupport> {            
            new UpdateSupport { UpdateSupportId =1, UpdateId = 1, UserId ="402bd590-fdc7-49ad-9728-40efbfe512ec"},
            new UpdateSupport { UpdateSupportId =2, UpdateId = 1, UserId ="402bd590-fdc7-49ad-9728-40efbfe512ed"},
            new UpdateSupport { UpdateSupportId =3, UpdateId = 1, UserId ="402bd590-fdc7-49ad-9728-40efbfe512ef"},
          
          }.AsEnumerable();
            updateSupportRepository.Setup(x => x.GetMany(It.IsAny<Expression<Func<UpdateSupport, bool>>>())).Returns(fake);
            GoalController controller = new GoalController(goalService, metricService, focusService, supportService, updateService, commentService, userService, securityTokenService, supportInvitationService, goalStatusService, commentUserService, updateSupportService, ControllerTestHelper.CreateMapper(), userMailer.Object);
            PartialViewResult result = controller.SupportersOfUpdate(1) as PartialViewResult;
            ClassicAssert.IsNotNull(result);
            ClassicAssert.IsInstanceOf(typeof(UpdateSupportersViewModel), result.ViewData.Model, "Wrong View Model");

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
