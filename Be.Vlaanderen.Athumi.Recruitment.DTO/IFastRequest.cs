namespace Be.Vlaanderen.Athumi.Recruitment.DTO;

/// <summary>
/// Marks a message that the Processor.Api handles on the regular (fast) queue.
/// Every consumer must handle a message with this marker; the Processor.Api checks this at startup.
/// </summary>
public interface IFastRequest;
