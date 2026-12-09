namespace Comanda.Stores.Infrastructure.IoC.Extensions;

[ExcludeFromCodeCoverage(Justification = "contains only dependency injection registration with no business logic.")]
public static class DataPersistenceExtension
{
    public static void AddDataPersistence(this IServiceCollection services, ISettings settings)
    {
        services.AddSingleton<IMongoDatabase>(provider =>
        {
            var mongoClient = new MongoClient(settings.Database.ConnectionString);
            var database = mongoClient.GetDatabase(settings.Database.DatabaseName);

            return database;
        });

        services.AddHostedService<MongoIndexInitializer>();
        services.AddTransient<IActivityCollection, ActivityCollection>();
        services.AddTransient<IEstablishmentCollection, EstablishmentCollection>();
        services.AddTransient<IProductCollection, ProductCollection>();
        services.AddTransient<ICredentialCollection, CredentialCollection>();
    }
}
