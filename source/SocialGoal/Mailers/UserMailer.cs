using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace SocialGoal.Web.Mailers
{
    /// <summary>
    /// Renders the Razor views under Views/UserMailer to HTML and sends them over SMTP.
    /// Replaces the MvcMailer based UserMailer: same subjects, same views and the same ViewBag values.
    /// </summary>
    public class UserMailer : IUserMailer
    {
        private readonly IRazorViewEngine viewEngine;
        private readonly ITempDataProvider tempDataProvider;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IServiceProvider serviceProvider;
        private readonly SmtpOptions options;
        private readonly ILogger<UserMailer> logger;

        public UserMailer(IRazorViewEngine viewEngine, ITempDataProvider tempDataProvider, IHttpContextAccessor httpContextAccessor, IServiceProvider serviceProvider, IOptions<SmtpOptions> options, ILogger<UserMailer> logger)
        {
            this.viewEngine = viewEngine;
            this.tempDataProvider = tempDataProvider;
            this.httpContextAccessor = httpContextAccessor;
            this.serviceProvider = serviceProvider;
            this.options = options.Value;
            this.logger = logger;
        }

        public Task WelcomeAsync()
        {
            return RenderAndSendAsync("Welcome", "Welcome", null, null);
        }

        public Task InviteAsync(string email, Guid groupIdToken)
        {
            return RenderAndSendAsync("Invite", "Invite", email, vd => vd["group"] = "gr:" + groupIdToken);
        }

        public Task SupportAsync(string email, Guid goalIdToken)
        {
            return RenderAndSendAsync("Support My Goal", "SupportGoal", email, vd => vd["goal"] = "go:" + goalIdToken);
        }

        public Task ResetPasswordAsync(string email, Guid passwordResetToken)
        {
            return RenderAndSendAsync("Reset Password", "PasswordReset", email, vd => vd["token"] = "pwreset:" + passwordResetToken);
        }

        public Task InviteNewUserAsync(string email, Guid registrationToken)
        {
            return RenderAndSendAsync("Invitation to SocialGoal", "InviteNewUser", email, vd => vd["token"] = "reg:" + registrationToken);
        }

        private async Task RenderAndSendAsync(string subject, string viewName, string recipient, Action<ViewDataDictionary> fillViewData)
        {
            var body = await RenderViewAsync(viewName, fillViewData);

            if (string.IsNullOrWhiteSpace(options.Host))
            {
                logger.LogWarning("Mail '{Subject}' to '{Recipient}' was not sent: no SMTP host is configured (section Smtp in appsettings.json).", subject, recipient);
                return;
            }

            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(string.IsNullOrWhiteSpace(options.From) ? "noreply@localhost" : options.From));
            if (!string.IsNullOrWhiteSpace(recipient))
            {
                message.To.Add(MailboxAddress.Parse(recipient));
            }
            message.Subject = subject;
            message.Body = new BodyBuilder { HtmlBody = body }.ToMessageBody();

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(options.Host, options.Port, options.EnableSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);
                if (!string.IsNullOrEmpty(options.UserName))
                {
                    await client.AuthenticateAsync(options.UserName, options.Password);
                }
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }

        private async Task<string> RenderViewAsync(string viewName, Action<ViewDataDictionary> fillViewData)
        {
            var httpContext = httpContextAccessor.HttpContext ?? new DefaultHttpContext { RequestServices = serviceProvider };
            var actionContext = new ActionContext(httpContext, httpContext.GetRouteData() ?? new RouteData(), new ActionDescriptor());
            var viewPath = "~/Views/UserMailer/" + viewName + ".cshtml";
            var result = viewEngine.GetView(null, viewPath, false);
            if (!result.Success)
            {
                throw new InvalidOperationException("The mail view '" + viewPath + "' was not found.");
            }

            var viewData = new ViewDataDictionary(new EmptyModelMetadataProvider(), new ModelStateDictionary());
            fillViewData?.Invoke(viewData);

            using (var writer = new StringWriter())
            {
                var viewContext = new ViewContext(actionContext, result.View, viewData, new TempDataDictionary(httpContext, tempDataProvider), writer, new HtmlHelperOptions());
                await result.View.RenderAsync(viewContext);
                return writer.ToString();
            }
        }
    }
}
