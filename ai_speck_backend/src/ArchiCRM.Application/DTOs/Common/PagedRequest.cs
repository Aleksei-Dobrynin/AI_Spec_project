namespace ArchiCRM.Application.DTOs.Common;

public class PagedRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Sort { get; set; }
    public string? Filter { get; set; }
}
