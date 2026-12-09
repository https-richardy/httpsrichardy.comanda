namespace Comanda.Subscriptions.Infrastructure.Persistence;

/*
 * Creates the MongoDB indexes backing the filter pipelines of this boundary.
 * Index creation is idempotent: re-running it with the same names and keys is a no-op,
 * so it is safe to execute on every application startup.
 */
public sealed class MongoIndexInitializer(IMongoDatabase database) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        /* SubscriptionPipelineDefinition.FilterSubscriptions filters by subscriber, external id and status. */
        var subscriptions = database.GetCollection<BsonDocument>(Collections.Subscriptions);
        await subscriptions.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Subscription.SubscriberId)
                    .Ascending(Documents.Subscription.Status),
                new CreateIndexOptions { Name = "ix_subscriptions_subscriber_status" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Subscription.ExternalId),
                new CreateIndexOptions { Name = "ix_subscriptions_external_id" }),
        ], cancellationToken: cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
