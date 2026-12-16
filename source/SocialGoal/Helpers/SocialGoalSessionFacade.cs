using Microsoft.AspNetCore.Http;

namespace SocialGoal.Web.Helpers
{
    public static class SocialGoalSessionFacade
    {
        private const string joinGroupOrGoal = "JoinGroupOrGoal";

        public static string GetJoinGroupOrGoal(ISession session)
        {
            return session.GetString(joinGroupOrGoal);
        }

        public static void SetJoinGroupOrGoal(ISession session, string value)
        {
            if (value == null)
            {
                session.Remove(joinGroupOrGoal);
            }
            else
            {
                session.SetString(joinGroupOrGoal, value);
            }
        }

        public static void Remove(ISession session, string sessionVariable)
        {
            if (sessionVariable != null)
            {
                session.Remove(sessionVariable);
            }
        }

        public static void Clear(ISession session)
        {
            session.Clear();
        }
    }
}
