using TMS.Domain.Shared.Interfaces;

namespace TMS.Domain.CommercialDomain.Offer.Events;

public record CreatingOrderDomainEvent(int OrderId) : IDomainEvent
{
    public DateTime OccurredOn => DateTime.UtcNow;
}
