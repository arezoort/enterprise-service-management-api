using ServiceManagement.Application.DTOs;
using ServiceManagement.Application.Exceptions;
using ServiceManagement.Application.Interfaces;
using ServiceManagement.Domain.Entities;
using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IDepartmentRepository _departmentRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public UserService(
        IUserRepository userRepository,
        IDepartmentRepository departmentRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _userRepository = userRepository;
        _departmentRepository = departmentRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<UserDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated ||
            (_currentUser.UserId != id &&
             !_currentUser.IsInRole(UserRole.Admin)))
        {
            throw new ForbiddenException("Access denied.");
        }

        var user = await FindUserAsync(id, cancellationToken);

        return MapToDto(user);
    }

    public async Task<IReadOnlyList<UserDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var users = await _userRepository.GetAllAsync(
            cancellationToken);

        return users.Select(MapToDto).ToList();
    }

    public async Task<UserDto> UpdateRoleAsync(
        Guid userId,
        UpdateUserRoleDto dto,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        if (_currentUser.UserId == userId)
            throw new ForbiddenException(
                "You cannot change your own role.");

        var user = await FindUserAsync(
            userId, cancellationToken);

        user.ChangeRole(dto.Role);

        await SaveUserAsync(user, cancellationToken);

        return MapToDto(user);
    }

    public async Task<UserDto> AssignDepartmentAsync(
        Guid userId,
        AssignDepartmentDto dto,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var user = await FindUserAsync(
            userId, cancellationToken);

        if (dto.DepartmentId.HasValue)
        {
            var department =
                await _departmentRepository.GetByIdAsync(
                    dto.DepartmentId.Value,
                    cancellationToken);

            if (department == null)
                throw new NotFoundException(
                    "Department not found.");

            if (!department.IsActive)
                throw new ConflictException(
                    "Department is inactive.");
        }

        user.AssignDepartment(dto.DepartmentId);

        await SaveUserAsync(user, cancellationToken);

        return MapToDto(user);
    }

    public async Task ActivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var user = await FindUserAsync(
            userId, cancellationToken);

        user.Activate();

        await SaveUserAsync(user, cancellationToken);
    }

    public async Task DeactivateAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        if (_currentUser.UserId == userId)
            throw new ForbiddenException(
                "You cannot deactivate your own account.");

        var user = await FindUserAsync(
            userId, cancellationToken);

        user.Deactivate();

        await SaveUserAsync(user, cancellationToken);
    }

    private async Task<User> FindUserAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(
            id, cancellationToken);

        return user ?? throw new NotFoundException(
            "User not found.");
    }

    private async Task SaveUserAsync(
        User user,
        CancellationToken cancellationToken)
    {
        _userRepository.Update(user);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);
    }

    private void EnsureAdmin()
    {
        if (!_currentUser.IsAuthenticated ||
            !_currentUser.IsInRole(UserRole.Admin))
        {
            throw new ForbiddenException(
                "Administrator access is required.");
        }
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Role,
            user.DepartmentId,
            user.IsActive,
            user.CreatedAt);
    }
}
