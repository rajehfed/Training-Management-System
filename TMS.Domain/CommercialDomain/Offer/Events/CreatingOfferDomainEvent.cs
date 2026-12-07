using TMS.Domain.Shared.Interfaces;

namespace TMS.Domain.CommercialDomain.Offer.Events;

public record CreatingOfferDomainEvent(int OfferId) : IDomainEvent
{
    public DateTime OccurredOn => DateTime.UtcNow;
}
