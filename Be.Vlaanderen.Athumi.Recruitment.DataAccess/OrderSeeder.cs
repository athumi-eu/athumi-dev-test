using Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Be.Vlaanderen.Athumi.Recruitment.DataAccess;

/// <summary>
/// Fills an empty database with 25 sample orders (fictitious data).
/// </summary>
internal static class OrderSeeder
{
    public const int OrderCount = 25;

    private static readonly string[] Customers =
    [
        "Lotte Peeters", "Jonas Janssens", "Emma Maes", "Lucas Jacobs", "Marie Willems",
        "Noah Claes", "Louise Goossens", "Arthur Wouters", "Elise De Smet", "Vic Mertens"
    ];

    private static readonly (string Product, decimal Price)[] Products =
    [
        ("Coffee beans 1 kg", 18.50m),
        ("Tea assortment", 7.95m),
        ("Espresso cups (set of 4)", 24.00m),
        ("Milk frother", 39.99m),
        ("Kettle", 49.00m),
        ("Coffee filters (100 pcs)", 3.49m)
    ];

    public static async Task SeedAsync(RecruitmentContext context, TimeProvider timeProvider, CancellationToken cancellationToken)
    {
        if (await context.Orders.AnyAsync(cancellationToken))
        {
            return;
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;

        for (var i = 0; i < OrderCount; i++)
        {
            var lines = Enumerable.Range(0, i % 3 + 1)
                .Select(j =>
                {
                    var (product, price) = Products[(i + j) % Products.Length];
                    return new OrderLineDraft(product, (i + j) % 4 + 1, price);
                })
                .ToList();

            var order = Order.Place(
                    Guid.CreateVersion7(),
                    Customers[i % Customers.Length],
                    lines,
                    now.AddHours(-(i + 1) * 7))
                .GetDataOrThrowIfInvalid();

            // Sample data is not published on the bus.
            order.DequeueDomainEvents();

            context.Orders.Add(order);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
