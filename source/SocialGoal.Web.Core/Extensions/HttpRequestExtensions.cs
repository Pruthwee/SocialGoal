using Microsoft.AspNetCore.Http;

namespace SocialGoal.Web.Core.Extensions
{
    public static class HttpRequestExtensions
    {
        /// <summary>
        /// Same check the ASP.NET MVC Request.IsAjaxRequest() made: the X-Requested-With header equals XMLHttpRequest
        /// (read from the headers, and for form posts and query strings as the old helper did).
        /// </summary>
        public static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request == null)
            {
                return false;
            }

            if (request.Query.TryGetValue("X-Requested-With", out var queryValue) && queryValue == "XMLHttpRequest")
            {
                return true;
            }

            if (request.Headers.TryGetValue("X-Requested-With", out var headerValue) && headerValue == "XMLHttpRequest")
            {
                return true;
            }

            if (request.HasFormContentType && request.Form.TryGetValue("X-Requested-With", out var formValue) && formValue == "XMLHttpRequest")
            {
                return true;
            }

            return false;
        }
    }
}
