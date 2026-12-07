using ServiceManagement.Domain.Common;
using ServiceManagement.Domain.Enums;

namespace ServiceManagement.Domain.Entities;

public class RequestHistory : BaseEntity
{
    public Guid ServiceRequestId { get; private set; }

    public Guid ChangedByUserId { get; private set; }

    public RequestStatus? PreviousStatus { get; private set; }

    public RequestStatus NewStatus { get; private set; }

    public string Action { get; private set; } = string.Empty;

    public string? Comments { get; private set; }

    private RequestHistory() { }

    public RequestHistory(
        Guid serviceRequestId,
        Guid changedByUserId,
        RequestStatus? previousStatus,
        RequestStatus newStatus,
        string action,
        string? comments = null)
    {
        if (serviceRequestId == Guid.Empty)
            throw new ArgumentException(
                "Invalid service request ID.",
                nameof(serviceRequestId));

        if (changedByUserId == Guid.Empty)
            throw new ArgumentException(
                "Invalid user ID.",
                nameof(changedByUserId));

        if (previousStatus.HasValue &&
            !Enum.IsDefined(previousStatus.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(previousStatus));
        }

        if (!Enum.IsDefined(newStatus))
            throw new ArgumentOutOfRangeException(
                nameof(newStatus));

        ArgumentException.ThrowIfNullOrWhiteSpace(action);

        ServiceRequestId = serviceRequestId;
        ChangedByUserId = changedByUserId;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        Action = action.Trim();
        Comments = comments?.Trim();
    }
}
