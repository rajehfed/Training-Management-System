using TMS.Domain.Commercial.Offer.Events;
using TMS.Domain.CommercialDomain.Offer.Events;
using TMS.Domain.Shared;
using TMS.Domain.Shared.Results;

namespace TMS.Domain.Commercial.Offer;

public class Offer : AggregateRoot<int>
{
    public int SellableItemId { get; private set; }
    public decimal ProductPrice { get; private set; }
    public OfferStatus Status { get; private set; } = OfferStatus.Draft;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    private Offer() : base(default) { }
    public Offer(
        int id,
        int sellableItemId,
        decimal productPrice,
        OfferStatus status,
        DateTime createdAt,
        DateTime? updatedAt) : base(id)
    {
        if (sellableItemId < 0)
            throw new DomainException(OfferError.InvalideSellableItem);

        if (productPrice < 0)
            throw new DomainException(OfferError.InvalidPrice);

        SellableItemId = sellableItemId;
        ProductPrice = productPrice;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Result<Offer> CreateOffer(int sellableItemId, decimal productPrice)
    {
        if (sellableItemId < 0)
            return OfferError.InvalideSellableItem;

        if (productPrice < 0)
            return OfferError.InvalidPrice;

        var offer = new Offer(
            id: 0,
            sellableItemId: sellableItemId,
            productPrice: productPrice,
            status: OfferStatus.Draft,
            createdAt: DateTime.UtcNow,
            updatedAt: null
        );

        offer.AddDomainEvent(new CreatingOfferDomainEvent(offer.Id));
        return offer;
    }

    public ResultBase ChangeSellableItem(int sellableItemId)
    {
        if (this.Status.Equals(OfferStatus.Archived) || this.Status.Equals(OfferStatus.Expired))
            return OfferError.InvalidStatus;

        if (sellableItemId < 0)
            return OfferError.InvalideSellableItem;

        this.SellableItemId = sellableItemId;
        this.UpdatedAt = DateTime.UtcNow;

        this.AddDomainEvent(new UpdatingOfferDomainEvent(this.Id));

        return ResultBase.Success();
    }
    public ResultBase ChangePrice(decimal newPrice)
    {
        if (Status.Equals(OfferStatus.Archived) || Status.Equals(OfferStatus.Expired))
            return OfferError.InvalidStatus;

        if (newPrice < 0)
            return OfferError.InvalidPrice;

        ProductPrice = newPrice;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new UpdatingOfferDomainEvent(Id));
        return ResultBase.Success();
    }
    public ResultBase ArchivingOffer()
    {
        if (this.Status.Equals(OfferStatus.Archived))
            return OfferError.AlreadyArchived;

        this.Status = OfferStatus.Archived;
        this.UpdatedAt = DateTime.UtcNow;

        this.AddDomainEvent(new ArchivingOfferDomainEvent(this.Id));
        return ResultBase.Success();
    }
    public ResultBase PublishOffer()
    {
        if (Status.Equals(OfferStatus.Published))
            return OfferError.AlreadyPublished;

        if (Status.Equals(OfferStatus.Archived) || Status.Equals(OfferStatus.Expired))
            return OfferError.InvalidStatus;

        Status = OfferStatus.Published;
        UpdatedAt = DateTime.UtcNow;

        AddDomainEvent(new PublishingOfferDomainEvent(Id));
        return ResultBase.Success();
    }
    public ResultBase InDraftOffer()
    {
        if (this.Status.Equals(OfferStatus.Draft))
            return OfferError.AlreadyInDraft;

        if (this.Status.Equals(OfferStatus.Archived) || this.Status.Equals(OfferStatus.Expired))
            return OfferError.InvalidStatus;

        Status = OfferStatus.Draft;
        UpdatedAt = DateTime.UtcNow;

        this.AddDomainEvent(new InDraftOfferDomainEvent(this.Id));
        return ResultBase.Success();
    }
    public ResultBase UpdateOfferDetails(int sellableItemId, decimal productPrice)
    {
        if (this.Status.Equals(OfferStatus.Archived) || this.Status.Equals(OfferStatus.Expired))
            return OfferError.InvalidStatus;

        if (sellableItemId < 0)
            return OfferError.InvalideSellableItem;

        if (productPrice < 0)
            return OfferError.InvalidPrice;

        this.SellableItemId = sellableItemId;
        this.ProductPrice = productPrice;
        this.UpdatedAt = DateTime.UtcNow;
        this.AddDomainEvent(new UpdatingOfferDomainEvent(this.Id));
        return ResultBase.Success();
    }
}
