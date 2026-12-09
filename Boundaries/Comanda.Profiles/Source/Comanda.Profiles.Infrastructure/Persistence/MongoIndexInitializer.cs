namespace Comanda.Profiles.Infrastructure.Persistence;

/*
 * Creates the MongoDB indexes backing the filter pipelines of this boundary.
 * Index creation is idempotent: re-running it with the same names and keys is a no-op,
 * so it is safe to execute on every application startup.
 */
public sealed class MongoIndexInitializer(IMongoDatabase database) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        /* CustomerFiltersPipelineDefinition.FilterCustomers filters by user, email, phone number and soft-delete flag. */
        var customers = database.GetCollection<BsonDocument>(Collections.Customers);
        await customers.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Customer.UserId)
                    .Ascending(Documents.Customer.IsDeleted),
                new CreateIndexOptions { Name = "ix_customers_user_is_deleted" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Customer.Email)
                    .Ascending(Documents.Customer.IsDeleted),
                new CreateIndexOptions { Name = "ix_customers_email_is_deleted" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Customer.PhoneNumber)
                    .Ascending(Documents.Customer.IsDeleted),
                new CreateIndexOptions { Name = "ix_customers_phone_number_is_deleted" }),
        ], cancellationToken: cancellationToken);

        /* OwnerFiltersPipelineDefinition.FilterOwners filters by user, email, phone number and soft-delete flag. */
        var owners = database.GetCollection<BsonDocument>(Collections.Owners);
        await owners.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Owner.UserId)
                    .Ascending(Documents.Owner.IsDeleted),
                new CreateIndexOptions { Name = "ix_owners_user_is_deleted" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Owner.Email)
                    .Ascending(Documents.Owner.IsDeleted),
                new CreateIndexOptions { Name = "ix_owners_email_is_deleted" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Owner.PhoneNumber)
                    .Ascending(Documents.Owner.IsDeleted),
                new CreateIndexOptions { Name = "ix_owners_phone_number_is_deleted" }),
        ], cancellationToken: cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
