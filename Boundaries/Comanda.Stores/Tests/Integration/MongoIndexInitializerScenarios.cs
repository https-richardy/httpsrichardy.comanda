using MongoDB.Bson;
using Comanda.Stores.Infrastructure.Constants;
using Comanda.Stores.Infrastructure.Persistence;

namespace Comanda.Stores.TestSuite.Integration;

public sealed class MongoIndexInitializerScenarios(MongoDatabaseFixture fixture) :
    IClassFixture<MongoDatabaseFixture>
{
    [Fact(DisplayName = "[integration] - when the mongo index initializer runs twice, the expected indexes exist and creation is idempotent")]
    public async Task When_MongoIndexInitializer_RunsTwice_Then_ExpectedIndexesExist()
    {
        /* arrange: create the index initializer against the test database */
        var initializer = new MongoIndexInitializer(fixture.Database);

        /* act: run index creation twice to prove it is idempotent */
        await initializer.StartAsync(TestContext.Current.CancellationToken);
        await initializer.StartAsync(TestContext.Current.CancellationToken);

        /* assert: every expected index exists on its collection */
        await AssertIndexesAsync(fixture.Database, Collections.Products, "ix_products_establishment_is_deleted_created_at", "ix_products_establishment_is_deleted_price");
        await AssertIndexesAsync(fixture.Database, Collections.Establishments, "ix_establishments_owner_is_deleted_created_at");
    }

    private static async Task AssertIndexesAsync(
        IMongoDatabase database, string collectionName, params string[] expectedNames)
    {
        var cursor = await database
            .GetCollection<BsonDocument>(collectionName)
            .Indexes
            .ListAsync(TestContext.Current.CancellationToken);

        var indexes = await cursor.ToListAsync(TestContext.Current.CancellationToken);
        var names = indexes.Select(index => index["name"].AsString).ToList();

        foreach (var expectedName in expectedNames)
            Assert.Contains(expectedName, names);
    }
}
