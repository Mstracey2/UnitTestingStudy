namespace CustomAPI.Tests;
using CustomAPI.Data;
using CustomAPI.Models;
using CustomAPI.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

// Runs the real repository against an in-memory SQLite database,
// so these tests cover the data layer that the controller tests mock out.
public class SqlVehicleRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;
    private readonly VehicleModel _golf = new() { ModelNumber = 1, Brand = "Volkswagen", Type = "Golf GTI", Price = 32000 };

    public SqlVehicleRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;

        using var context = new AppDbContext(_options);
        context.Database.EnsureCreated();
        context.Vehicles.Add(_golf);
        context.SaveChanges();
    }

    public void Dispose() => _connection.Dispose();

    private AppDbContext NewContext() => new(_options);

    [Fact]
    public async Task GetAsync_WhenVehicleExists_ReturnsIt()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());

        // When
        var vehicle = await repo.GetAsync(_golf.ModelNumber);

        // Then
        Assert.NotNull(vehicle);
        Assert.Equal("Volkswagen", vehicle.Brand);
        Assert.Equal(32000, vehicle.Price);
    }

    [Fact]
    public async Task GetAsync_WhenVehicleDoesNotExist_ReturnsNull()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());

        // When
        var vehicle = await repo.GetAsync(99);

        // Then
        Assert.Null(vehicle);
    }

    [Fact]
    public async Task AddAsync_SavesVehicleToDatabase()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());
        var focus = new VehicleModel { ModelNumber = 2, Brand = "Ford", Type = "Focus", Price = 18000 };

        // When
        var added = await repo.AddAsync(focus);

        // Then
        Assert.Same(focus, added);
        var saved = await NewContext().Vehicles.FindAsync(2);
        Assert.NotNull(saved);
        Assert.Equal("Focus", saved.Type);
    }

    [Fact]
    public async Task AddAsync_WithNull_ReturnsNullAndSavesNothing()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());

        // When
        var added = await repo.AddAsync(null!);

        // Then
        Assert.Null(added);
        Assert.Equal(1, await NewContext().Vehicles.CountAsync());
    }

    [Fact]
    public async Task AddAsync_WithExistingModelNumber_Throws()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());
        var duplicate = new VehicleModel { ModelNumber = _golf.ModelNumber, Brand = "Audi", Type = "A3", Price = 30000 };

        // When / Then
        await Assert.ThrowsAsync<DbUpdateException>(() => repo.AddAsync(duplicate));
    }

    [Fact]
    public async Task DeleteAsync_WhenVehicleExists_RemovesItAndReturnsTrue()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());

        // When
        var deleted = await repo.DeleteAsync(_golf.ModelNumber);

        // Then
        Assert.True(deleted);
        Assert.Null(await NewContext().Vehicles.FindAsync(_golf.ModelNumber));
    }

    [Fact]
    public async Task DeleteAsync_WhenVehicleDoesNotExist_ReturnsFalse()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());

        // When
        var deleted = await repo.DeleteAsync(99);

        // Then
        Assert.False(deleted);
    }

    [Fact]
    public async Task UpdateAsync_WhenVehicleExists_SavesChangesAndReturnsTrue()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());
        var changes = new VehicleModel { Brand = "Volkswagen", Type = "Golf R", Price = 40000 };

        // When
        var updated = await repo.UpdateAsync(changes, _golf.ModelNumber);

        // Then
        Assert.True(updated);
        var saved = await NewContext().Vehicles.FindAsync(_golf.ModelNumber);
        Assert.Equal("Golf R", saved!.Type);
        Assert.Equal(40000, saved.Price);
    }

    [Fact]
    public async Task UpdateAsync_WhenVehicleDoesNotExist_ReturnsFalse()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());

        // When
        var updated = await repo.UpdateAsync(_golf, 99);

        // Then
        Assert.False(updated);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEveryVehicle()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());

        // When
        var vehicles = await repo.GetAllAsync();

        // Then
        var only = Assert.Single(vehicles);
        Assert.Equal("Golf GTI", only.Type);
    }

    [Fact]
    public async Task GetAllAsync_WhenTableIsEmpty_ReturnsEmpty()
    {
        // Given
        var repo = new SqlVehicleRepository(NewContext());
        await repo.DeleteAsync(_golf.ModelNumber);

        // When
        var vehicles = await repo.GetAllAsync();

        // Then
        Assert.Empty(vehicles);
    }
}
