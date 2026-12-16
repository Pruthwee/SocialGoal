using System;

namespace SocialGoal.Web.Core
{
    public static class HtmlExtensions
    {
        public static String LimitLength(this String str,int length)
        {
            if(str.Length>length)
            {
                return str.Substring(0, length) + ".. ";
            }
            else
            {
                return str;
            }
        }
    }
}
