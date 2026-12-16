using System.Data.Entity;
using SocialGoal.Data.Models;
using SocialGoal.Model.Models;
using System.Collections.Generic;

namespace SocialGoal.Data
{
    /// <summary>
    /// Creates the database with its lookup rows when it does not exist yet.
    /// An existing database is never dropped or changed.
    /// </summary>
    public class GoalsSampleData : IDatabaseInitializer<SocialGoalEntities>
    {
        public void InitializeDatabase(SocialGoalEntities context)
        {
            if (context.Database.CreateIfNotExists())
            {
                Seed(context);
            }
        }

        protected virtual void Seed(SocialGoalEntities context)
        {
            new List<Metric>
            {
                new Metric { Type ="%"},
                new Metric { Type ="$"},
                new Metric { Type ="$ M"},
                new Metric { Type ="Rs"},
                new Metric { Type ="Hours"},
                new Metric { Type ="Km"},
                new Metric { Type ="Kg"},
                new Metric { Type ="Years"}

            }.ForEach(m => context.Metrics.Add(m));

            new List<GoalStatus>
            {
                new GoalStatus{GoalStatusType="In Progress"},
                new GoalStatus{GoalStatusType="On Hold"},
                new GoalStatus{GoalStatusType="Completed"}
            }.ForEach(m => context.GoalStatus.Add(m));

            context.Commit();

        }

    }
}
