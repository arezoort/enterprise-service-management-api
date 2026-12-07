using ServiceManagement.Domain.Common;
using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Domain.Entities;

public class ServiceRequest : BaseEntity
{
    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public RequestStatus Status { get; private set; }
        = RequestStatus.Pending;

    public RequestPriority Priority { get; private set; }

    public Guid RequesterId { get; private set; }

    public Guid DepartmentId { get; private set; }

    public Guid? AssignedAgentId { get; private set; }

    public DateTime? ResolvedAt { get; private set; }

    public DateTime? ClosedAt { get; private set; }

    private ServiceRequest() { }

    public ServiceRequest(
        string title,
        string description,
        Guid requesterId,
        Guid departmentId,
        RequestPriority priority = RequestPriority.Medium)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        if (requesterId == Guid.Empty)
            throw new ArgumentException("Invalid requester ID.");

        if (departmentId == Guid.Empty)
            throw new ArgumentException("Invalid department ID.");

        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        Title = title.Trim();
        Description = description.Trim();
        RequesterId = requesterId;
        DepartmentId = departmentId;
        Priority = priority;
    }

    public void AssignTo(Guid agentId)
    {
        if (agentId == Guid.Empty)
            throw new ArgumentException("Invalid agent ID.");

        if (Status is not (RequestStatus.Pending
            or RequestStatus.Assigned))
        {
            throw new InvalidOperationException(
                "Request cannot be assigned in its current status.");
        }

        AssignedAgentId = agentId;
        Status = RequestStatus.Assigned;

        MarkAsUpdated();
    }

    public void ChangePriority(RequestPriority priority)
    {
        if (!Enum.IsDefined(priority))
            throw new ArgumentOutOfRangeException(nameof(priority));

        if (Status is RequestStatus.Closed
            or RequestStatus.Cancelled
            or RequestStatus.Rejected)
        {
            throw new InvalidOperationException(
                "Cannot change priority of a finalized request.");
        }

        Priority = priority;

        MarkAsUpdated();
    }

    public void ChangeStatus(RequestStatus newStatus)
    {
        if (newStatus == Status)
            return;

        if (!IsValidTransition(Status, newStatus))
        {
            throw new InvalidOperationException(
                $"Invalid status transition: {Status} to {newStatus}.");
        }

        Status = newStatus;

        if (newStatus == RequestStatus.Resolved)
            ResolvedAt = DateTime.UtcNow;

        if (newStatus == RequestStatus.Closed)
            ClosedAt = DateTime.UtcNow;

        MarkAsUpdated();
    }

    private static bool IsValidTransition(
        RequestStatus current,
        RequestStatus next)
    {
        return (current, next) switch
        {
            (RequestStatus.Pending,
                RequestStatus.Rejected) => true,

            (RequestStatus.Pending,
                RequestStatus.Cancelled) => true,

            (RequestStatus.Assigned,
                RequestStatus.InProgress) => true,

            (RequestStatus.Assigned,
                RequestStatus.Cancelled) => true,

            (RequestStatus.InProgress,
                RequestStatus.Resolved) => true,

            (RequestStatus.InProgress,
                RequestStatus.Cancelled) => true,

            (RequestStatus.Resolved,
                RequestStatus.Closed) => true,

            _ => false
        };
    }
}
