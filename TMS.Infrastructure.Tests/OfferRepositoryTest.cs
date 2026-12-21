using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using TMS.Infrastructure.Dapper;
using TMS.Infrastructure.Repository;

namespace TMS.Infrastructure.Tests;

public class OfferRepositoryTest : IAsyncLifetime
{
    private const string TestConnectionString =
        "Host=localhost;Port=5432;Database=TMS_DB;Username=postgres;Password=36025135;SearchPath=public;";

    private NpgsqlConnection _connection = null!;
    private NpgsqlTransaction _transaction = null!;
    private OfferRepository _offerRepository = null!;

    public async Task DisposeAsync()
    {
        await _transaction.RollbackAsync();
        await _transaction.DisposeAsync();
        await _connection.DisposeAsync();
    }

    public async Task InitializeAsync()
    {
        _connection = new NpgsqlConnection(TestConnectionString);
        await _connection.OpenAsync();
        _transaction = await _connection.BeginTransactionAsync();

        var settings = new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = TestConnectionString
        };

        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();

        var connectionFactory = new DbConnectionFactory(configuration);
        _offerRepository = new OfferRepository(connectionFactory);
    }

    [Fact]
    public async Task IsSellableItemExistsAsync_ShouldReturnTrue_WhenOfferExists()
    {
        const int testItemId = 900001;
        await using var conn = new NpgsqlConnection(TestConnectionString);

        try
        {
            await conn.ExecuteAsync(@"
            INSERT INTO public.offer (SellableItemId, ProductPrice, Status, CreatedAt)
            VALUES (@Id, 10.00, 'Published', NOW());", new { Id = testItemId });

            var exists = await _offerRepository.IsSellableItemExistsAsync(testItemId, CancellationToken.None);
            Assert.True(exists);
        }
        finally
        {
            await conn.ExecuteAsync("DELETE FROM public.offer WHERE SellableItemId = @Id;", new { Id = testItemId });
        }
    }
}
