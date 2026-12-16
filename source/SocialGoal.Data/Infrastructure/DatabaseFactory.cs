using SocialGoal.Data.Models;

namespace SocialGoal.Data.Infrastructure
{
public class DatabaseFactory : Disposable, IDatabaseFactory
{
    private readonly string connectionString;
    private SocialGoalEntities dataContext;

    public DatabaseFactory(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public SocialGoalEntities Get()
    {
        return dataContext ?? (dataContext = new SocialGoalEntities(connectionString));
    }
    protected override void DisposeCore()
    {
        if (dataContext != null)
            dataContext.Dispose();
    }
}
}
