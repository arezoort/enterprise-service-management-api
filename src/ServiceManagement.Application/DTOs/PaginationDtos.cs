using System.ComponentModel.DataAnnotations;
using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Application.DTOs;

public sealed record RequestFilterDto
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    public Guid? RequesterId { get; init; }

    public Guid? DepartmentId { get; init; }

    public Guid? AssignedAgentId { get; init; }

    public RequestStatus? Status { get; init; }

    public RequestPriority? Priority { get; init; }

    [StringLength(200)]
    public string? SearchTerm { get; init; }
}

public sealed record PagedResultDto<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize)
{
    public int TotalPages =>
        (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasPreviousPage => PageNumber > 1;

    public bool HasNextPage => PageNumber < TotalPages;
}
