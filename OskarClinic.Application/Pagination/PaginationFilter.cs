using System;

namespace OskarClinic.Application.Pagination;

public class PaginationFilter
{
    private const int MaxPageSize = 100;
    private int _page = 1;
    private int _pageSize = 10;
    public int Page
    {
        get => _page;
        set
        {
            if(value < 1)
            {
                _page =1;
            }
            else
            {
                _page = value;
            }
        }
    }

}
