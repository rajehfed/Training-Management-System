using TMS.Domain.Shared.Interfaces;

namespace TMS.Domain.TrainingDomain.TrainingBatch.Events;

public record TrainingBatchCancelledDomainEvent(int TrainingBatchId) : IDomainEvent
{
    public DateTime OccurredOn => DateTime.UtcNow;
}
