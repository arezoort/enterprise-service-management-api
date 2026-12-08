using ServiceManagement.Application.DTOs;
using ServiceManagement.Application.Exceptions;
using ServiceManagement.Application.Interfaces;
using ServiceManagement.Domain.Entities;
using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUser;

    public DepartmentService(
        IDepartmentRepository repository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUser)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task<DepartmentDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        var department = await FindDepartmentAsync(
            id, cancellationToken);

        return MapToDto(department);
    }

    public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        EnsureAuthenticated();

        var departments = await _repository.GetAllAsync(
            cancellationToken);

        return departments.Select(MapToDto).ToList();
    }

    public async Task<DepartmentDto> CreateAsync(
        CreateDepartmentDto dto,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var name = dto.Name.Trim();

        if (await _repository.ExistsByNameAsync(
            name, cancellationToken))
        {
            throw new ConflictException(
                "Department already exists.");
        }

        var department = new Department(
            name, dto.Description);

        await _repository.AddAsync(
            department, cancellationToken);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);

        return MapToDto(department);
    }

    public async Task<DepartmentDto> UpdateAsync(
        Guid id,
        UpdateDepartmentDto dto,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var department = await FindDepartmentAsync(
            id, cancellationToken);

        var name = dto.Name.Trim();

        if (!string.Equals(
                department.Name,
                name,
                StringComparison.OrdinalIgnoreCase) &&
            await _repository.ExistsByNameAsync(
                name, cancellationToken))
        {
            throw new ConflictException(
                "Department already exists.");
        }

        department.UpdateDetails(
            name, dto.Description);

        await SaveAsync(department, cancellationToken);

        return MapToDto(department);
    }

    public async Task ActivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var department = await FindDepartmentAsync(
            id, cancellationToken);

        department.Activate();

        await SaveAsync(department, cancellationToken);
    }

    public async Task DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        EnsureAdmin();

        var department = await FindDepartmentAsync(
            id, cancellationToken);

        department.Deactivate();

        await SaveAsync(department, cancellationToken);
    }

    private async Task<Department> FindDepartmentAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(
            id, cancellationToken);

        return department ?? throw new NotFoundException(
            "Department not found.");
    }

    private async Task SaveAsync(
        Department department,
        CancellationToken cancellationToken)
    {
        _repository.Update(department);

        await _unitOfWork.SaveChangesAsync(
            cancellationToken);
    }

    private void EnsureAuthenticated()
    {
        if (!_currentUser.IsAuthenticated)
            throw new UnauthorizedAccessException(
                "Authentication is required.");
    }

    private void EnsureAdmin()
    {
        EnsureAuthenticated();

        if (!_currentUser.IsInRole(UserRole.Admin))
            throw new ForbiddenException(
                "Administrator access is required.");
    }

    private static DepartmentDto MapToDto(
        Department department)
    {
        return new DepartmentDto(
            department.Id,
            department.Name,
            department.Description,
            department.IsActive,
            department.CreatedAt,
            department.UpdatedAt);
    }
}
