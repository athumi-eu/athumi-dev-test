using Be.Vlaanderen.Athumi.Recruitment.DataAccess;
using Microsoft.EntityFrameworkCore;

namespace Be.Vlaanderen.Athumi.Recruitment.Tests.Common;

public static class TestDatabase
{
    /// <summary>
    /// An empty in-memory database, unique per test.
    /// </summary>
    public static RecruitmentContext CreateContext(string testName) =>
        new(new DbContextOptionsBuilder<RecruitmentContext>()
            .UseInMemoryDatabase(testName + Guid.NewGuid())
            .Options);
}
