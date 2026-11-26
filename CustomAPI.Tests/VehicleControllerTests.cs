namespace CustomAPI.Tests;
using CustomAPI.Controllers;
using CustomAPI.Models;
using CustomAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

public class VehicleControllerTests
{
    private readonly Mock<IVehicleRepository> _repo = new();
    private readonly VehiclesController _controller;
    private readonly VehicleModel _golf = new() { ModelNumber = 1, Brand = "Volkswagen", Type = "Golf GTI", Price = 32000 };

    public VehicleControllerTests()
    {
        _controller = new VehiclesController(_repo.Object);
    }

    [Fact]
    public async Task GetVehicle_WhenVehicleExists_ReturnsOkWithVehicle()
    {
        // Given
        _repo.Setup(r => r.GetAsync(_golf.ModelNumber)).ReturnsAsync(_golf);

        // When
        var result = await _controller.GetVehicle(1);

        // Then
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(_golf, ok.Value);
    }

    [Fact]
    public async Task GetVehicle_WhenVehicleDoesNotExist_ReturnsNotFound()
    {
        // Given
        _repo.Setup(r => r.GetAsync(99)).ReturnsAsync((VehicleModel?)null);

        // When
        var result = await _controller.GetVehicle(99);

        // Then
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task GetAllVehicles_ReturnsOkWithAllVehicles()
    {
        // Given
        var focus = new VehicleModel { ModelNumber = 2, Brand = "Ford", Type = "Focus", Price = 18000 };
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<VehicleModel> { _golf, focus });

        // When
        var result = await _controller.GetAllVehicles();

        // Then
        var ok = Assert.IsType<OkObjectResult>(result);
        var vehicles = Assert.IsAssignableFrom<IEnumerable<VehicleModel>>(ok.Value);
        Assert.Equal(new[] { _golf, focus }, vehicles);
    }

    [Fact]
    public async Task GetAllVehicles_WhenThereAreNoVehicles_ReturnsOkWithEmptyList()
    {
        // Given
        _repo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<VehicleModel>());

        // When
        var result = await _controller.GetAllVehicles();

        // Then
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Empty(Assert.IsAssignableFrom<IEnumerable<VehicleModel>>(ok.Value));
    }

    [Fact]
    public async Task CreateVehicle_ReturnsCreatedWithVehicle()
    {
        // Given
        _repo.Setup(r => r.AddAsync(_golf)).ReturnsAsync(_golf);

        // When
        var result = await _controller.AddVehicle(_golf);

        // Then
        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(_golf, created.Value);
        _repo.Verify(r => r.AddAsync(_golf), Times.Once);
    }

    [Fact]
    public async Task CreateVehicle_PointsLocationAtGetVehicle()
    {
        // Given
        _repo.Setup(r => r.AddAsync(_golf)).ReturnsAsync(_golf);

        // When
        var result = await _controller.AddVehicle(_golf);

        // Then
        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(VehiclesController.GetVehicle), created.ActionName);
        Assert.Equal(_golf.ModelNumber, created.RouteValues!["modelNumber"]);
    }

    [Theory]
    [InlineData(-500)]
    [InlineData(-1)]
    [InlineData(-0.01)]
    public async Task CreateVehicle_WithNegativePrice_ReturnsBadRequest(decimal price)
    {
        // Given
        var badCar = new VehicleModel { ModelNumber = 2, Brand = "Ford", Type = "Focus", Price = price };

        // When
        var result = await _controller.AddVehicle(badCar);

        // Then
        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Price Cannot Be Negative", badRequest.Value);
        _repo.Verify(r => r.AddAsync(It.IsAny<VehicleModel>()), Times.Never);   // nothing saved!
    }

    [Fact]
    public async Task CreateVehicle_WithZeroPrice_IsAllowed()
    {
        // Given
        var freeCar = new VehicleModel { ModelNumber = 3, Brand = "Fiat", Type = "Panda", Price = 0 };
        _repo.Setup(r => r.AddAsync(freeCar)).ReturnsAsync(freeCar);

        // When
        var result = await _controller.AddVehicle(freeCar);

        // Then
        Assert.IsType<CreatedAtActionResult>(result);
        _repo.Verify(r => r.AddAsync(freeCar), Times.Once);
    }

    [Fact]
    public async Task UpdateVehicle_WhenVehicleExists_ReturnsOkWithVehicle()
    {
        // Given
        var updated = new VehicleModel { ModelNumber = 1, Brand = "Volkswagen", Type = "Golf R", Price = 40000 };
        _repo.Setup(r => r.UpdateAsync(updated, 1)).ReturnsAsync(true);

        // When
        var result = await _controller.UpdateVehicle(updated, 1);

        // Then
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(updated, ok.Value);
        _repo.Verify(r => r.UpdateAsync(updated, 1), Times.Once);
    }

    [Fact]
    public async Task UpdateVehicle_WhenVehicleDoesNotExist_ReturnsNotFound()
    {
        // Given
        _repo.Setup(r => r.UpdateAsync(_golf, 99)).ReturnsAsync(false);

        // When
        var result = await _controller.UpdateVehicle(_golf, 99);

        // Then
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task UpdateVehicle_WithNoVehicle_ReturnsNotFoundWithoutCallingRepository()
    {
        // When
        var result = await _controller.UpdateVehicle(null!, 1);

        // Then
        Assert.IsType<NotFoundResult>(result);
        _repo.Verify(r => r.UpdateAsync(It.IsAny<VehicleModel>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteVehicle_WhenVehicleExists_ReturnsOk()
    {
        // Given
        _repo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);

        // When
        var result = await _controller.DeleteVehicle(1);

        // Then
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(true, ok.Value);
        _repo.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteVehicle_WhenVehicleDoesNotExist_ReturnsNotFound()
    {
        // Given
        _repo.Setup(r => r.DeleteAsync(1)).ReturnsAsync(false);

        // When
        var result = await _controller.DeleteVehicle(1);

        // Then
        Assert.IsType<NotFoundResult>(result);
    }
}
