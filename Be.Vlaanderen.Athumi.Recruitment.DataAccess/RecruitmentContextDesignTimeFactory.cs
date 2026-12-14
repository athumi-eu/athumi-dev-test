using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Be.Vlaanderen.Athumi.Recruitment.DataAccess;

/// <summary>
/// Used by <c>dotnet ef</c> to create migrations without starting a host.
/// </summary>
public class RecruitmentContextDesignTimeFactory : IDesignTimeDbContextFactory<RecruitmentContext>
{
    public RecruitmentContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<RecruitmentContext>()
            .UseNpgsql(ServiceCollectionExtensions.LocalConnectionString)
            .Options;

        return new RecruitmentContext(options);
    }
}
