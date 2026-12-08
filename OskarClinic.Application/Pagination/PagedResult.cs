using System;

namespace OskarClinic.Application.Pagination;

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages
    {
        get
        {
            if (PageSize <= 0)
            {
                return 0;
            }
            else
            {
                return (TotalCount + PageSize - 1) / PageSize;
            }
        }
    }
}
