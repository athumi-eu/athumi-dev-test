using Be.Vlaanderen.Athumi.Recruitment.Domain.Notifications;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Be.Vlaanderen.Athumi.Recruitment.DataAccess.Configurations;

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public const string Schema = "notifications";

    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("notifications", Schema);

        builder.HasKey(notification => notification.Id);
        builder.Property(notification => notification.Id).ValueGeneratedNever();

        builder.Property(notification => notification.OrderId).IsRequired();
        builder.HasIndex(notification => notification.OrderId);

        builder.Property(notification => notification.Message)
            .HasMaxLength(Notification.MessageMaxLength)
            .IsRequired();

        builder.Property(notification => notification.CreatedAtUtc).IsRequired();
        builder.HasIndex(notification => notification.CreatedAtUtc);

        builder.Ignore(notification => notification.DomainEvents);
    }
}
