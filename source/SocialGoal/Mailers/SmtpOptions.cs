namespace SocialGoal.Web.Mailers
{
    /// <summary>
    /// SMTP settings (section "Smtp" of appsettings.json). Replaces the system.net/mailSettings section of Web.config.
    /// The old Web.config did not configure a server, so Host is empty until a deployment sets one.
    /// </summary>
    public class SmtpOptions
    {
        public string Host { get; set; }
        public int Port { get; set; } = 25;
        public bool EnableSsl { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string From { get; set; }
    }
}
