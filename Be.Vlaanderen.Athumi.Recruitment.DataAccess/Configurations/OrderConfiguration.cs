using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Be.Vlaanderen.Athumi.Recruitment.DataAccess.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public const string Schema = "orders";

    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders", Schema);

        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedNever();

        builder.Property(order => order.CustomerName)
            .HasConversion(name => name.Value, value => CustomerName.Rehydrate(value))
            .HasMaxLength(CustomerName.MaxLength)
            .IsRequired();

        builder.Property(order => order.PlacedAtUtc).IsRequired();
        builder.HasIndex(order => order.PlacedAtUtc);

        builder.Ignore(order => order.Total);
        builder.Ignore(order => order.DomainEvents);

        // Order lines belong to the aggregate: owned entities in their own table.
        builder.OwnsMany(order => order.Lines, lines =>
        {
            lines.ToTable("order_lines", Schema);
            lines.WithOwner().HasForeignKey("OrderId");
            lines.Property<int>("Id").ValueGeneratedOnAdd();
            lines.HasKey("Id");

            lines.Property(line => line.ProductName)
                .HasMaxLength(OrderLine.ProductNameMaxLength)
                .IsRequired();

            lines.Property(line => line.Quantity).IsRequired();

            lines.Property(line => line.UnitPrice)
                .HasConversion(money => money.Amount, value => Money.Rehydrate(value))
                .HasPrecision(18, 2)
                .IsRequired();

            lines.Ignore(line => line.LineTotal);
        });

        builder.Navigation(order => order.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
