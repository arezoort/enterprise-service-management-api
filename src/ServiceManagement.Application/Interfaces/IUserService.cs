using ServiceManagement.Application.DTOs;

namespace ServiceManagement.Application.Interfaces;

public interface IUserService
{
    Task<UserDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<UserDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<UserDto> UpdateRoleAsync(
        Guid userId,
        UpdateUserRoleDto dto,
        CancellationToken cancellationToken = default);

    Task<UserDto> AssignDepartmentAsync(
        Guid userId,
        AssignDepartmentDto dto,
        CancellationToken cancellationToken = default);

    Task ActivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}
