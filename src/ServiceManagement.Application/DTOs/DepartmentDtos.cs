using System.ComponentModel.DataAnnotations;

namespace ServiceManagement.Application.DTOs;

public sealed record CreateDepartmentDto(
    [Required, StringLength(150)]
    string Name,

    [StringLength(1000)]
    string Description
);

public sealed record UpdateDepartmentDto(
    [Required, StringLength(150)]
    string Name,

    [StringLength(1000)]
    string Description
);

public sealed record DepartmentDto(
    Guid Id,
    string Name,
    string Description,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
