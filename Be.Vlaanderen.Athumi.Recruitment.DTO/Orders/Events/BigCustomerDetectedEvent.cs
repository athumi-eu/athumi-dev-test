namespace Be.Vlaanderen.Athumi.Recruitment.DTO.Orders.Events;

public record BigCustomerDetectedEvent(string CustomerName, decimal Total);
