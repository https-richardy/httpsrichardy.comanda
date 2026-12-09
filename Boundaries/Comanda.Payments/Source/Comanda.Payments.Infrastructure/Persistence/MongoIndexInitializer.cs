namespace Comanda.Payments.Infrastructure.Persistence;

/*
 * Creates the MongoDB indexes backing the filter pipelines of this boundary.
 * Index creation is idempotent: re-running it with the same names and keys is a no-op,
 * so it is safe to execute on every application startup.
 */
public sealed class MongoIndexInitializer(IMongoDatabase database) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        /* PaymentPipelineDefinition.FilterPayments filters by payer, external/reference ids, status and created-at range. */
        var payments = database.GetCollection<BsonDocument>(Collections.Payments);
        await payments.Indexes.CreateManyAsync(
        [
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Payment.PayerId)
                    .Ascending(Documents.Payment.Status)
                    .Ascending(Documents.Payment.CreatedAt),
                new CreateIndexOptions { Name = "ix_payments_payer_status_created_at" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Payment.ExternalId),
                new CreateIndexOptions { Name = "ix_payments_external_id" }),
            new CreateIndexModel<BsonDocument>(
                Builders<BsonDocument>.IndexKeys
                    .Ascending(Documents.Payment.ReferenceId),
                new CreateIndexOptions { Name = "ix_payments_reference_id" }),
        ], cancellationToken: cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
