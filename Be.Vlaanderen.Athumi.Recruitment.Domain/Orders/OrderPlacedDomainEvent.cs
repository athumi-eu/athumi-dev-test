namespace Be.Vlaanderen.Athumi.Recruitment.Domain.Orders;

public sealed record OrderPlacedDomainEvent(
    Guid OrderId,
    string CustomerName,
    decimal Total,
    DateTime PlacedAtUtc) : IDomainEvent;
