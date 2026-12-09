namespace Comanda.Stores.Infrastructure.Persistence;

/*
 * Creates the MongoDB indexes backing the filter pipelines of this boundary.
 * Index creation is idempotent: re-running it with the same names and keys is a no-op,
 * so it is safe to execute on every application startup.
 */
public sealed class MongoIndexInitializer(IMongoDatabase database) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        /* ProductPipelineDefinition.FilterProducts filters by establishment, soft-delete flag, price and created-at ranges. */
        var products = database.GetCollection<BsonDocument>(Collections.Products);
        await products.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Products.EstablishmentId)
                    .Ascending(Documents.Products.IsDeleted)
                    .Ascending(Documents.Products.CreatedAt),
                new CreateIndexOptions { Name = "ix_products_establishment_is_deleted_created_at" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Products.EstablishmentId)
                    .Ascending(Documents.Products.IsDeleted)
                    .Ascending(Documents.Products.Price),
                new CreateIndexOptions { Name = "ix_products_establishment_is_deleted_price" }),
        ], cancellationToken: cancellationToken);

        /* EstablishmentPipelineDefinition.FilterEstablishments filters by owner, soft-delete flag and created-at range. */
        var establishments = database.GetCollection<BsonDocument>(Collections.Establishments);
        await establishments.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Establishment.OwnerId)
                    .Ascending(Documents.Establishment.IsDeleted)
                    .Ascending(Documents.Establishment.CreatedAt),
                new CreateIndexOptions { Name = "ix_establishments_owner_is_deleted_created_at" }),
        ], cancellationToken: cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
