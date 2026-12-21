using ParcelPoint.Common.Models;
using ParcelPoint.Common.Services;

namespace ParcelPoint.Tests;

public class CrudServiceAsyncTests : IDisposable
{
    private readonly string _file = Path.Combine(Path.GetTempPath(), $"parcels_{Guid.NewGuid():N}.json");
    private readonly CrudServiceAsync<Parcel> _service;

    public CrudServiceAsyncTests()
    {
        _service = new CrudServiceAsync<Parcel>(_file);
    }

    public void Dispose()
    {
        if (File.Exists(_file)) File.Delete(_file);
    }

    [Fact]
    public async Task CreateAsync_AddsElement_AndReadAsyncReturnsIt()
    {
        var parcel = Parcel.CreateNew();

        var created = await _service.CreateAsync(parcel);
        var read = await _service.ReadAsync(parcel.Id);

        Assert.True(created);
        Assert.Same(parcel, read);
    }

    [Fact]
    public async Task CreateAsync_SameElementTwice_ReturnsFalse()
    {
        var parcel = Parcel.CreateNew();
        await _service.CreateAsync(parcel);

        var second = await _service.CreateAsync(parcel);

        Assert.False(second);
        Assert.Single(_service);
    }

    [Fact]
    public async Task ReadAsync_UnknownId_ThrowsKeyNotFound()
    {
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.ReadAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task UpdateAsync_ExistingElement_ReturnsTrueAndChangesData()
    {
        var parcel = Parcel.CreateNew();
        await _service.CreateAsync(parcel);
        parcel.ChangeStatus(ParcelStatus.Arrived);

        var updated = await _service.UpdateAsync(parcel);

        Assert.True(updated);
        Assert.Equal(ParcelStatus.Arrived, (await _service.ReadAsync(parcel.Id)).Status);
    }

    [Fact]
    public async Task UpdateAsync_MissingElement_ReturnsFalse()
    {
        Assert.False(await _service.UpdateAsync(Parcel.CreateNew()));
    }

    [Fact]
    public async Task RemoveAsync_RemovesElement()
    {
        var parcel = Parcel.CreateNew();
        await _service.CreateAsync(parcel);

        var removed = await _service.RemoveAsync(parcel);

        Assert.True(removed);
        Assert.Empty(await _service.ReadAllAsync());
    }

    [Theory]
    [InlineData(1, 10, 10)]
    [InlineData(3, 10, 5)]
    [InlineData(4, 10, 0)]
    public async Task ReadAllAsync_WithPagination_ReturnsCorrectPage(int page, int amount, int expected)
    {
        for (int i = 0; i < 25; i++) await _service.CreateAsync(Parcel.CreateNew());

        var result = await _service.ReadAllAsync(page, amount);

        Assert.Equal(expected, result.Count());
    }

    [Fact]
    public async Task ReadAllAsync_PagesDoNotOverlap()
    {
        for (int i = 0; i < 20; i++) await _service.CreateAsync(Parcel.CreateNew());

        var p1 = (await _service.ReadAllAsync(1, 10)).Select(x => x.Id);
        var p2 = (await _service.ReadAllAsync(2, 10)).Select(x => x.Id);

        Assert.Empty(p1.Intersect(p2));
    }

    [Fact]
    public async Task ReadAllAsync_InvalidPage_Throws()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _service.ReadAllAsync(0, 10));
    }

    [Fact]
    public async Task ParallelCreate_IsThreadSafe()
    {
        await Parallel.ForEachAsync(Enumerable.Range(0, 1000), async (_, _) =>
            await _service.CreateAsync(Parcel.CreateNew()));

        Assert.Equal(1000, _service.Count);
        Assert.Equal(1000, _service.Select(x => x.Id).Distinct().Count());
    }

    [Fact]
    public async Task SaveAsync_ThenLoadAsync_RestoresAllElements()
    {
        for (int i = 0; i < 50; i++) await _service.CreateAsync(Parcel.CreateNew());

        var saved = await _service.SaveAsync();
        var restored = new CrudServiceAsync<Parcel>(_file);
        var loaded = await restored.LoadAsync();

        Assert.True(saved);
        Assert.True(loaded);
        Assert.Equal(50, restored.Count);
        Assert.True(_service.Select(x => x.Id).OrderBy(x => x).SequenceEqual(restored.Select(x => x.Id).OrderBy(x => x)));
    }

    [Fact]
    public async Task ConcurrentSaveAsync_DoesNotCorruptFile()
    {
        for (int i = 0; i < 100; i++) await _service.CreateAsync(Parcel.CreateNew());

        var results = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => _service.SaveAsync()));
        var restored = new CrudServiceAsync<Parcel>(_file);
        await restored.LoadAsync();

        Assert.All(results, Assert.True);
        Assert.Equal(100, restored.Count);
    }

    [Fact]
    public void Enumerator_ReturnsAllElements()
    {
        var items = Enumerable.Range(0, 5).Select(_ => Customer.CreateNew()).ToList();
        var service = new CrudServiceAsync<Customer>(_file);
        foreach (var c in items) service.CreateAsync(c).Wait();

        Assert.Equal(5, service.Count());
    }
}
