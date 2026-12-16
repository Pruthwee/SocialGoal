using Microsoft.AspNetCore.Http;

namespace SocialGoal.Model.Models
{
    public class ProfilePic
    {
        public IFormFile fileData { get; set; }

        public string SecurityToken { get; set; }

        public string Filename { get; set; }
    }
}
