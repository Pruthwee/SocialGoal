using System.IO;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace SocialGoal.Web.Helpers
{
    public static class ViewComponentExtensions
    {
        /// <summary>
        /// Renders a view component and returns its output as a string. Replaces the old
        /// Html.Action(...) calls whose result was used as a string inside a view (for example
        /// to compare it with "0" or to concatenate it with a caption).
        /// </summary>
        public static async Task<string> RenderToStringAsync(this IViewComponentHelper component, string name, object arguments = null)
        {
            var content = await component.InvokeAsync(name, arguments);
            using (var writer = new StringWriter())
            {
                content.WriteTo(writer, HtmlEncoder.Default);
                return writer.ToString();
            }
        }
    }
}
