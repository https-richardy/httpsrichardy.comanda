using MongoDB.Bson;
using Comanda.Profiles.Infrastructure.Constants;
using Comanda.Profiles.Infrastructure.Persistence;

namespace Comanda.Profiles.TestSuite.Integration;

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
        await AssertIndexesAsync(fixture.Database, Collections.Customers, "ix_customers_user_is_deleted", "ix_customers_email_is_deleted", "ix_customers_phone_number_is_deleted");
        await AssertIndexesAsync(fixture.Database, Collections.Owners, "ix_owners_user_is_deleted", "ix_owners_email_is_deleted", "ix_owners_phone_number_is_deleted");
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
