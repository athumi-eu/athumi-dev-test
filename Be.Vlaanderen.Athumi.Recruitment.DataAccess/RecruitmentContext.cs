using Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;
using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Be.Vlaanderen.Athumi.Recruitment.DataAccess;

public class RecruitmentContext(DbContextOptions<RecruitmentContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RecruitmentContext).Assembly);
    }
}
