using System.ComponentModel.DataAnnotations;
using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Application.DTOs;

public sealed record CreateServiceRequestDto(
    [Required, StringLength(200)]
    string Title,

    [Required, StringLength(4000)]
    string Description,

    Guid DepartmentId,

    RequestPriority Priority = RequestPriority.Medium
);

public sealed record AssignRequestDto(
    Guid AgentId
);

public sealed record UpdateRequestStatusDto(
    RequestStatus Status,

    [StringLength(2000)]
    string? Comments = null
);

public sealed record UpdateRequestPriorityDto(
    RequestPriority Priority
);

public sealed record ServiceRequestDto(
    Guid Id,
    string Title,
    string Description,
    RequestStatus Status,
    RequestPriority Priority,
    Guid RequesterId,
    Guid DepartmentId,
    Guid? AssignedAgentId,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    DateTime? ResolvedAt,
    DateTime? ClosedAt
);

public sealed record RequestHistoryDto(
    Guid Id,
    Guid ServiceRequestId,
    Guid ChangedByUserId,
    RequestStatus? PreviousStatus,
    RequestStatus NewStatus,
    string Action,
    string? Comments,
    DateTime CreatedAt
);
