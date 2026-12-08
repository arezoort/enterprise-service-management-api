using ServiceManagement.Application.DTOs;

namespace ServiceManagement.Application.Interfaces;

public interface IServiceRequestService
{
    Task<ServiceRequestDto> CreateAsync(
        CreateServiceRequestDto dto,
        CancellationToken cancellationToken = default);

    Task<ServiceRequestDto> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PagedResultDto<ServiceRequestDto>> SearchAsync(
        RequestFilterDto filter,
        CancellationToken cancellationToken = default);

    Task<ServiceRequestDto> AssignAsync(
        Guid requestId,
        AssignRequestDto dto,
        CancellationToken cancellationToken = default);

    Task<ServiceRequestDto> UpdateStatusAsync(
        Guid requestId,
        UpdateRequestStatusDto dto,
        CancellationToken cancellationToken = default);

    Task<ServiceRequestDto> UpdatePriorityAsync(
        Guid requestId,
        UpdateRequestPriorityDto dto,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RequestHistoryDto>> GetHistoryAsync(
        Guid requestId,
        CancellationToken cancellationToken = default);
}
