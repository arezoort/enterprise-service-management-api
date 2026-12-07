using System.ComponentModel.DataAnnotations;
using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Application.DTOs;

public sealed record RegisterUserDto(
    [Required, StringLength(150)]
    string FullName,

    [Required, EmailAddress, StringLength(254)]
    string Email,

    [Required, StringLength(128, MinimumLength = 12)]
    string Password
);

public sealed record LoginDto(
    [Required, EmailAddress, StringLength(254)]
    string Email,

    [Required, StringLength(128)]
    string Password
);

public sealed record UserDto(
    Guid Id,
    string FullName,
    string Email,
    UserRole Role,
    Guid? DepartmentId,
    bool IsActive,
    DateTime CreatedAt
);

public sealed record AuthResponseDto(
    string AccessToken,
    DateTime ExpiresAt,
    UserDto User
);

public sealed record UpdateUserRoleDto(
    UserRole Role
);

public sealed record AssignDepartmentDto(
    Guid? DepartmentId
);
