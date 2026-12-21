using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using ParcelPoint.Infrastructure.Models;
using ParcelPoint.Infrastructure.Repositories;

namespace ParcelPoint.Nosql;

/// <summary>
/// Репозиторій над нереляційною базою даних MongoDB. Реалізує той самий інтерфейс IRepository&lt;T&gt;,
/// що і репозиторій Entity Framework, тому CRUD сервіс може працювати з обома.
/// </summary>
public class MongoRepository<T> : IRepository<T> where T : class, IEntityModel
{
    private static bool _configured;
    private static readonly object ConfigLock = new();
    private readonly IMongoCollection<T> _collection;

    public MongoRepository(IMongoDatabase database, string? collectionName = null)
    {
        Configure();
        _collection = database.GetCollection<T>(collectionName ?? typeof(T).Name.Replace("Model", "s"));
    }

    // Guid зберігаємо у стандартному вигляді, decimal як Decimal128, навігаційні колекції не зберігаємо
    private static void Configure()
    {
        lock (ConfigLock)
        {
            if (_configured) return;
#pragma warning disable CS0618 // режим V3: Guid завжди у стандартному форматі UUID
            BsonDefaults.GuidRepresentationMode = GuidRepresentationMode.V3;
#pragma warning restore CS0618
            BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
            BsonSerializer.TryRegisterSerializer(new DecimalSerializer(BsonType.Decimal128));
            BsonClassMap.TryRegisterClassMap<PersonModel>(cm => { cm.AutoMap(); cm.SetIsRootClass(true); });
            BsonClassMap.TryRegisterClassMap<CustomerModel>(cm =>
            {
                cm.AutoMap();
                cm.UnmapMember(x => x.Parcels);
                cm.UnmapMember(x => x.LoyaltyCard);
            });
            BsonClassMap.TryRegisterClassMap<CourierModel>(cm =>
            {
                cm.AutoMap();
                cm.UnmapMember(x => x.Parcels);
                cm.UnmapMember(x => x.PickupPoints);
            });
            BsonClassMap.TryRegisterClassMap<ParcelModel>(cm =>
            {
                cm.AutoMap();
                cm.UnmapMember(x => x.Customer);
                cm.UnmapMember(x => x.Courier);
                cm.UnmapMember(x => x.PickupPoint);
                cm.MapMember(x => x.Status).SetSerializer(new EnumSerializer<ParcelPoint.Common.Models.ParcelStatus>(BsonType.String));
            });
            _configured = true;
        }
    }

    // фільтр за полем _id (до нього відображається властивість Id)
    private static FilterDefinition<T> ById(Guid id) =>
        new BsonDocumentFilterDefinition<T>(new BsonDocument("_id", new BsonBinaryData(id, GuidRepresentation.Standard)));

    public async Task<T> GetByIdAsync(Guid id) =>
        await _collection.Find(ById(id)).FirstOrDefaultAsync()
        ?? throw new KeyNotFoundException($"{typeof(T).Name} з Id {id} не знайдено");

    public async Task<IEnumerable<T>> GetAllAsync() => await _collection.Find(FilterDefinition<T>.Empty).ToListAsync();

    public Task AddAsync(T entity) => _collection.InsertOneAsync(entity);

    public Task Update(T entity) => _collection.ReplaceOneAsync(ById(entity.Id), entity);

    public Task Delete(T entity) => _collection.DeleteOneAsync(ById(entity.Id));

    // MongoDB записує зміни одразу, окремого збереження не потрібно
    public Task<int> SaveChangesAsync() => Task.FromResult(1);

    public IQueryable<T> Query() => _collection.AsQueryable();
}
