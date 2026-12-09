namespace Comanda.Orders.Infrastructure.Persistence;

/*
 * Creates the MongoDB indexes backing the filter pipelines of this boundary.
 * Index creation is idempotent: re-running it with the same names and keys is a no-op,
 * so it is safe to execute on every application startup.
 */
public sealed class MongoIndexInitializer(IMongoDatabase database) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        /* OrderPipelineDefinition.FilterOrders filters by code, merchant, consumer, status and created-at range. */
        var orders = database.GetCollection<BsonDocument>(Collections.Orders);
        await orders.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Orders.Merchant)
                    .Ascending(Documents.Orders.Status)
                    .Ascending(Documents.Orders.CreatedAt),
                new CreateIndexOptions { Name = "ix_orders_merchant_status_created_at" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Orders.Consumer)
                    .Ascending(Documents.Orders.CreatedAt),
                new CreateIndexOptions { Name = "ix_orders_consumer_created_at" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Orders.Code),
                new CreateIndexOptions { Name = "ix_orders_code" }),
        ], cancellationToken: cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
