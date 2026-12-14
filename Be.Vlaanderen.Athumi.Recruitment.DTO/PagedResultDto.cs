namespace Be.Vlaanderen.Athumi.Recruitment.DTO;

/// <summary>
/// One page of a larger list.
/// </summary>
public class PagedResultDto<T>
{
    /// <summary>The items on this page.</summary>
    public IList<T> Items { get; set; } = [];

    /// <summary>The page number, starting at 1.</summary>
    public int Page { get; set; }

    /// <summary>The maximum number of items per page.</summary>
    public int PageSize { get; set; }

    /// <summary>The total number of items across all pages.</summary>
    public int TotalCount { get; set; }
}
