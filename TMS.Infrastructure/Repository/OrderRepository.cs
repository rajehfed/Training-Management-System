using Dapper;
using Npgsql;
using TMS.Application.Shared.Interfaces;
using TMS.Domain.Commercial.Order;
using TMS.Infrastructure.Dapper;

namespace TMS.Infrastructure.Repository;

public class OrderRepository : IOrderRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;

    public OrderRepository(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken = default)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"
            INSERT INTO public.customerOrder(
                StudentId, 
                CreatedAt, 
                UpdatedAt
            )
            VALUES (
                @StudentId, 
                @CreatedAt, 
                @UpdatedAt
            );";

        var command = new CommandDefinition(
            query, 
            new
            {
                order.StudentId,
                order.CreatedAt,
                order.UpdatedAt
            },
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);
    }

    public async Task AddOrderItemAsync(
        int orderId, 
        int offerId, 
        decimal price, 
        CancellationToken cancellationToken = default)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"
            INSERT INTO public.OrderItem(
                OfferId, 
                OrderId, 
                PurchasedPrice,
            )
            VALUES (
                @OfferId, 
                @OrderId, 
                @PurchasedPrice
            )
            RETURNING OrderItemId AS Id;";

        var command = new CommandDefinition(
            query,
            new
            {
                OfferId = offerId,
                OrderId = orderId,
                PurchasedPrice = price
            },
            cancellationToken: cancellationToken
        );

        await connection.ExecuteScalarAsync<int>(command);
    }

    public Task DeleteAsync(Order order, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsAsync(int orderId, CancellationToken cancellationToken = default)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = "SELECT EXISTS(SELECT 1 FROM public.CustomerOrder WHERE OrderId = @OrderId);";

        var command = new CommandDefinition(
            query,
            new { OrderId = orderId },
            cancellationToken: cancellationToken
        );

        return await connection.ExecuteScalarAsync<bool>(command);
    }

    public async Task<IReadOnlyCollection<Order>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"
            SELECT 
                OrderId AS Id, 
                StudentId, 
                CreatedAt, 
                UpdatedAt 
            FROM public.CustomerOrder;";

        var command = new CommandDefinition(
            query,
            cancellationToken: cancellationToken
        );

        var result = await connection.QueryAsync<Order>(command);

        return result.ToList();
    }

    public async Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"
            SELECT 
                OrderId AS Id, 
                StudentId, 
                CreatedAt, 
                UpdatedAt 
            FROM public.CustomerOrder 
            WHERE OrderId = @OrderId;";

        var command = new CommandDefinition(
            query,
            new { OrderId = orderId },
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<Order>(command);
    }

    public async Task<Order?> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"
            SELECT 
                OrderId AS Id, 
                StudentId, 
                CreatedAt, 
                UpdatedAt 
            FROM public.CustomerOrder 
            WHERE StudentId = @StudentId;";

        var command = new CommandDefinition(
            query,
            new { studentId },
            cancellationToken: cancellationToken
        );

        return await connection.QueryFirstOrDefaultAsync<Order>(command);
    }

    public async Task RemoveOrderItemAsync(int orderItemId, CancellationToken cancellationToken = default)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"DELETE FROM public.orderitem WHERE OrderItemId = @OrderItemId;";
        var command = new CommandDefinition(
            query,
            new { OrderItemId = orderItemId },
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken = default)
    {
        using var connection = (NpgsqlConnection)_dbConnectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);

        const string query = @"
            UPDATE public.customerorder SET 
                StudentId=@StudentId,
                CreatedAt=@CreatedAt, 
                UpdatedAt=@UpdatedAt
	        WHERE OrderId = @OrderId";

        var command = new CommandDefinition(
            query,
            new { 
                OrderId = order.Id,
                order.StudentId,
                order.CreatedAt,
                order.UpdatedAt
            },
            cancellationToken: cancellationToken
        );

        await connection.ExecuteAsync(command);
    }
}
