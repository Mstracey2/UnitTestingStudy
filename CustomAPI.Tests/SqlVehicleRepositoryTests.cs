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
}
