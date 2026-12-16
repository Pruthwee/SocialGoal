using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using SocialGoal.Mappings;
using SocialGoal.Model.Models;

namespace SocialGoal.Tests.Helpers
{
    /// <summary>
    /// Shared set-up for the controller tests (replaces the System.Web mocks of the old tests:
    /// HttpContextBase, FormsAuthenticationTicket, IPrincipal and so on).
    /// </summary>
    public static class ControllerTestHelper
    {
        /// <summary>An authenticated principal with the claims the application's sign-in writes.</summary>
        public static ClaimsPrincipal CreatePrincipal(string userId, string userName, params string[] roles)
        {
            var identity = new ClaimsIdentity("TestAuthentication", ClaimTypes.Name, ClaimTypes.Role);
            identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, userId));
            identity.AddClaim(new Claim(ClaimTypes.Name, userName));
            foreach (var role in roles)
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, role));
            }
            return new ClaimsPrincipal(identity);
        }

        /// <summary>
        /// Gives the controller a HttpContext (with session, TempData and a URL helper) and, when a user id is given,
        /// a signed-in user.
        /// </summary>
        public static DefaultHttpContext SetContext(Controller controller, string userId = null, string userName = null, params string[] roles)
        {
            var httpContext = new DefaultHttpContext();
            httpContext.Session = new TestSession();
            if (userId != null)
            {
                httpContext.User = CreatePrincipal(userId, userName ?? userId, roles);
            }
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext,
                RouteData = new RouteData(),
                ActionDescriptor = new ControllerActionDescriptor()
            };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
            var url = new Mock<IUrlHelper>();
            url.Setup(u => u.Action(It.IsAny<UrlActionContext>())).Returns("/");
            url.Setup(u => u.IsLocalUrl(It.IsAny<string>())).Returns<string>(s => !string.IsNullOrEmpty(s) && s.StartsWith("/") && !s.StartsWith("//"));
            controller.Url = url.Object;
            return httpContext;
        }

        /// <summary>The application's mapper, built from its two AutoMapper profiles.</summary>
        public static IMapper CreateMapper()
        {
            var configuration = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<DomainToViewModelMappingProfile>();
                cfg.AddProfile<ViewModelToDomainMappingProfile>();
            }, NullLoggerFactory.Instance);
            return configuration.CreateMapper();
        }

        /// <summary>A real UserManager on top of the given in-memory store.</summary>
        public static UserManager<ApplicationUser> CreateUserManager(IUserStore<ApplicationUser> store)
        {
            var options = Options.Create(new IdentityOptions());
            options.Value.Password.RequireDigit = false;
            options.Value.Password.RequireLowercase = false;
            options.Value.Password.RequireUppercase = false;
            options.Value.Password.RequireNonAlphanumeric = false;
            options.Value.Password.RequiredLength = 6;
            return new UserManager<ApplicationUser>(
                store,
                options,
                new PasswordHasher<ApplicationUser>(),
                new IUserValidator<ApplicationUser>[0],
                new IPasswordValidator<ApplicationUser>[0],
                new UpperInvariantLookupNormalizer(),
                new IdentityErrorDescriber(),
                null,
                NullLogger<UserManager<ApplicationUser>>.Instance);
        }
    }

    /// <summary>A dictionary based ISession (the old tests mocked HttpSessionStateBase).</summary>
    public class TestSession : ISession
    {
        private readonly Dictionary<string, byte[]> values = new Dictionary<string, byte[]>();

        public string Id { get; } = Guid.NewGuid().ToString();
        public bool IsAvailable => true;
        public IEnumerable<string> Keys => values.Keys;
        public void Clear() => values.Clear();
        public Task CommitAsync(System.Threading.CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task LoadAsync(System.Threading.CancellationToken cancellationToken = default) => Task.CompletedTask;
        public void Remove(string key) => values.Remove(key);
        public void Set(string key, byte[] value) => values[key] = value;
        public bool TryGetValue(string key, out byte[] value) => values.TryGetValue(key, out value);
    }
}
