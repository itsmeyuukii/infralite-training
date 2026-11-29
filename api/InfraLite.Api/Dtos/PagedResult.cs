namespace InfraLite.Api.Dtos;

/// <summary>One page of a list, plus the total so the web app can draw the pager.</summary>
public record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);

/// <summary>Query string for list endpoints: ?search=davao&amp;page=1&amp;pageSize=10</summary>
public class ListQuery
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;

    public int SafePage => Math.Max(1, Page);
    public int SafePageSize => Math.Clamp(PageSize, 1, 100);
    public int Skip => (SafePage - 1) * SafePageSize;
}
