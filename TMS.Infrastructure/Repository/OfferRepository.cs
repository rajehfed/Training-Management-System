using Dapper;
using Npgsql;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Offer;
using TMS.Infrastructure.Dapper;

namespace TMS.Infrastructure.Repository;

public class OfferRepository : IOfferRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public OfferRepository(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task AddAsync(Offer offer, CancellationToken cancellationToken)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string query = @"
            INSERT INTO public.offer(
	            SellableItemId, 
	            ProductPrice, 
	            Status, 
	            CreatedAt, 
	            UpdatedAt
            )
            VALUES (
	            @SellableItemId, 
	            @ProductPrice, 
	            @Status, 
	            @CreatedAt, 
	            @UpdatedAt
            );";

        var command = new CommandDefinition(
            query, 
            new {
                offer.SellableItemId,
                offer.ProductPrice,
                Status = offer.Status.Name,
                offer.CreatedAt,
                offer.UpdatedAt
            }, 
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }

    public async Task<List<Offer>> GetAllAsync(CancellationToken cancellationToken)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string query = @"
            SELECT 
                OfferId AS Id, 
                SellableItemId, 
                ProductPrice, 
                Status, 
                CreatedAt, 
                UpdatedAt
            FROM public.offer;";

        var command = new CommandDefinition(query, cancellationToken: cancellationToken);
        var result = await connection.QueryAsync<Offer>(command);

        return [.. result];
    }

    public async Task<Offer?> GetByIdAsync(int offerId, CancellationToken cancellationToken)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync();

        const string query = @"
            SELECT 
                OfferId AS Id, 
                SellableItemId, 
                ProductPrice, 
                Status, 
                CreatedAt, 
                UpdatedAt
            FROM public.offer
            WHERE OfferId = @OfferId;";

        var command = new CommandDefinition(query, new { OfferId = offerId }, cancellationToken: cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<Offer>(command);
    }

    public async Task<List<Offer>> GetBySellableItemIdAsync(int sellableItemId, CancellationToken cancellationToken)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"
            SELECT 
                OfferId, 
                SellableItemId, 
                ProductPrice, 
                Status, 
                CreatedAt, 
                UpdatedAt
            FROM public.offer
            WHERE SellableItemId = @SellableItemId;";

        var command = new CommandDefinition(query, new { SellableItemId = sellableItemId }, cancellationToken: cancellationToken);
        var result = await connection.QueryAsync<Offer>(command);

        return [.. result];
    }

    public async Task<bool> IsSellableItemExistsAsync(int sellableItemId, CancellationToken cancellationToken)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"
            SELECT EXISTS(
                SELECT 1
                FROM public.sellableitem
                WHERE SellableItemId = @SellableItemId)";

        var command = new CommandDefinition(query, new { SellableItemId = sellableItemId }, cancellationToken: cancellationToken);
        return await connection.QueryFirstOrDefaultAsync<bool>(command);
    }

    public async Task UpdateAsync(Offer offer, CancellationToken cancellationToken)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        connection.Open();

        const string query = @"
            UPDATE public.offer
	            SET 
		            SellableItemId=@SellableItemId,
		            ProductPrice=@ProductPrice, 
		            Status=@Status, 
		            Createdat=@Createdat, 
		            Updatedat=@Updatedat
            WHERE OfferId = @OfferId;
        ";
        var command = new CommandDefinition(
            query,
            new {
                OfferId = offer.Id,
                offer.SellableItemId,
                offer.ProductPrice,
                Status = offer.Status.Name,
                offer.CreatedAt,
                offer.UpdatedAt
            }, 
            cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }
}
