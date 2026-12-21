using MongoDB.Driver;

namespace ParcelPoint.Nosql;

public static class MongoFactory
{
    public static IMongoDatabase? TryConnect(string connectionString = "mongodb://localhost:27017", string database = "parcelpoint")
    {
        // режим V3 треба увімкнути до створення клієнта, щоб Guid записувались як стандартний UUID
#pragma warning disable CS0618
        MongoDB.Bson.BsonDefaults.GuidRepresentationMode = MongoDB.Bson.GuidRepresentationMode.V3;
#pragma warning restore CS0618
        try
        {
            var settings = MongoClientSettings.FromConnectionString(connectionString);
            settings.ServerSelectionTimeout = TimeSpan.FromSeconds(3);
            var client = new MongoClient(settings);
            var db = client.GetDatabase(database);
            db.RunCommand<MongoDB.Bson.BsonDocument>(new MongoDB.Bson.BsonDocument("ping", 1));
            return db;
        }
        catch
        {
            return null;
        }
    }
}
