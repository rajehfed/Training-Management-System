using TMS.Domain.Shared.Interfaces;

namespace TMS.Domain.CommercialDomain.Order.Events;

public record OrderItemPriceUpdatedDomainEvent(int OrderId, int OfferId, decimal NewPrice) : IDomainEvent
{
    public DateTime OccurredOn => DateTime.UtcNow;
}
