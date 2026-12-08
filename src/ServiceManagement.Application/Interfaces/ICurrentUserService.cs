using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Application.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }

    string? Email { get; }

    UserRole? Role { get; }

    Guid? DepartmentId { get; }

    bool IsAuthenticated { get; }

    bool IsInRole(UserRole role);
}
