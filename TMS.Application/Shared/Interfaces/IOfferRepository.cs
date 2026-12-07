using TMS.Domain.Commercial.Offer;

namespace TMS.Application.Shared.Interfaces;

public interface IOfferRepository
{
    Task AddAsync(Offer offer, CancellationToken cancellationToken);
    Task UpdateAsync(Offer offer, CancellationToken cancellationToken);
}
