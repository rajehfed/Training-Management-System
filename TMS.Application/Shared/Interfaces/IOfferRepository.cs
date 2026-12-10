using TMS.Domain.Commercial.Offer;

namespace TMS.Application.Shared.Interfaces;

public interface IOfferRepository
{
    Task AddAsync(Offer offer, CancellationToken cancellationToken);
    Task UpdateAsync(Offer offer, CancellationToken cancellationToken);
    Task<Offer?> GetByIdAsync(int offerId, CancellationToken cancellationToken);
    Task<bool> IsSellableItemExistsAsync(int sellableItemId, CancellationToken cancellationToken);
    Task<List<Offer>> GetBySellableItemIdAsync(int sellableItemId, CancellationToken cancellationToken);
    Task<List<Offer>> GetAllAsync(CancellationToken cancellationToken);
}
