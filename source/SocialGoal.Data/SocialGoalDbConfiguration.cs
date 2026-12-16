using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;

namespace SocialGoal.Data.Models
{
    /// <summary>
    /// Code-based Entity Framework 6 configuration. Entity Framework 6 on modern .NET does not read
    /// the entityFramework section of Web.config, so the SQL Server provider and the default
    /// connection factory are registered here.
    /// </summary>
    public class SocialGoalDbConfiguration : DbConfiguration
    {
        public SocialGoalDbConfiguration()
        {
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
            SetDefaultConnectionFactory(new SqlConnectionFactory());
        }
    }
}
