using ServiceManagement.Domain.Entities;
using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Application.Interfaces;

public interface IServiceRequestRepository
{
    Task<ServiceRequest?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<(IReadOnlyList<ServiceRequest> Items, int TotalCount)>
        SearchAsync(
            int pageNumber,
            int pageSize,
            Guid? requesterId = null,
            Guid? departmentId = null,
            Guid? assignedAgentId = null,
            RequestStatus? status = null,
            RequestPriority? priority = null,
            string? searchTerm = null,
            CancellationToken cancellationToken = default);

    Task AddAsync(
        ServiceRequest request,
        CancellationToken cancellationToken = default);

    void Update(ServiceRequest request);

    Task AddHistoryAsync(
        RequestHistory history,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RequestHistory>> GetHistoryAsync(
        Guid requestId,
        CancellationToken cancellationToken = default);
}
