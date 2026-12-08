using System;
using OskarClinic.Application.Pagination;
using OskarClinic.Domain.Enums;

namespace OskarClinic.Application.Features.Pets;

public class PetFilter:PaginationFilter
{
    public string? Search { get; set; }
    public string? Species { get; set; }
    public LocationStatus? LocationStatus { get; set; }
    public Guid? OwnerId { get; set; }
}
