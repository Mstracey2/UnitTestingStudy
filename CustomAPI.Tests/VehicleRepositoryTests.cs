namespace CustomAPI.Tests;
using CustomAPI.Models;
using CustomAPI.Repositories;

// Tests for the in-memory repository: no database, just a list.
public class VehicleRepositoryTests
{
    private readonly VehicleRepository _repo = new();
    private readonly VehicleModel _golf = new() { ModelNumber = 1, Brand = "Volkswagen", Type = "Golf GTI", Price = 32000 };

    [Fact]
    public async Task GetAllAsync_WhenNothingAdded_ReturnsEmpty()
    {
        // When
        var vehicles = await _repo.GetAllAsync();

        // Then
        Assert.Empty(vehicles);
    }

    [Fact]
    public async Task AddAsync_ThenGetAsync_ReturnsTheAddedVehicle()
    {
        // Given
        await _repo.AddAsync(_golf);

        // When
        var vehicle = await _repo.GetAsync(_golf.ModelNumber);

        // Then
        Assert.Same(_golf, vehicle);
    }

    [Fact]
    public async Task AddAsync_WithNull_ReturnsNullAndAddsNothing()
    {
        // When
        var added = await _repo.AddAsync(null!);

        // Then
        Assert.Null(added);
        Assert.Empty(await _repo.GetAllAsync());
    }

    [Fact]
    public async Task GetAsync_WhenVehicleDoesNotExist_ReturnsNull()
    {
        // When
        var vehicle = await _repo.GetAsync(99);

        // Then
        Assert.Null(vehicle);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEveryAddedVehicle()
    {
        // Given
        var focus = new VehicleModel { ModelNumber = 2, Brand = "Ford", Type = "Focus", Price = 18000 };
        await _repo.AddAsync(_golf);
        await _repo.AddAsync(focus);

        // When
        var vehicles = await _repo.GetAllAsync();

        // Then
        Assert.Equal(new[] { _golf, focus }, vehicles);
    }

    [Fact]
    public async Task UpdateAsync_WhenVehicleExists_ChangesItsDetailsAndReturnsTrue()
    {
        // Given
        await _repo.AddAsync(_golf);
        var changes = new VehicleModel { Brand = "Volkswagen", Type = "Golf R", Price = 40000 };

        // When
        var updated = await _repo.UpdateAsync(changes, _golf.ModelNumber);

        // Then
        Assert.True(updated);
        var saved = await _repo.GetAsync(_golf.ModelNumber);
        Assert.Equal("Golf R", saved!.Type);
        Assert.Equal(40000, saved.Price);
        Assert.Equal(_golf.ModelNumber, saved.ModelNumber);   // the key is not overwritten
    }

    [Fact]
    public async Task UpdateAsync_WhenVehicleDoesNotExist_ReturnsFalse()
    {
        // When
        var updated = await _repo.UpdateAsync(_golf, 99);

        // Then
        Assert.False(updated);
    }

    [Fact]
    public async Task DeleteAsync_WhenVehicleExists_RemovesItAndReturnsTrue()
    {
        // Given
        await _repo.AddAsync(_golf);

        // When
        var deleted = await _repo.DeleteAsync(_golf.ModelNumber);

        // Then
        Assert.True(deleted);
        Assert.Null(await _repo.GetAsync(_golf.ModelNumber));
    }

    [Fact]
    public async Task DeleteAsync_WhenVehicleDoesNotExist_ReturnsFalse()
    {
        // When
        var deleted = await _repo.DeleteAsync(99);

        // Then
        Assert.False(deleted);
    }
}
