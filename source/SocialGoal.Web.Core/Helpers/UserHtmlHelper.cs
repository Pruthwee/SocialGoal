using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace SocialGoal.Web.Core.Helpers
{
    public class UserHtmlHelper: BaseHtmlHelper
    {
        public UserHtmlHelper(IHtmlHelper html, IUrlHelper url) : base(html,url)
        {
        }

        public IHtmlContent Avatar(string profilePicUrl, object htmlAttributes=null)
        {
            var src = string.IsNullOrEmpty(profilePicUrl) ? 
                Url.Content("~/Content/templatemo_329_blue_urban/images/facebook-avatar.png")
                : Url.Content(profilePicUrl);
            var tag = new TagBuilder("img");
            tag.MergeAttributes(HtmlHelper.AnonymousObjectToHtmlAttributes(htmlAttributes), true);
            tag.AddCssClass("thumbnail");
            tag.Attributes["src"] = src;
            tag.TagRenderMode = TagRenderMode.SelfClosing;
            return tag;
        }
    }
}
