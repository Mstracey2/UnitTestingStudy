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
    public async Task GetVehicle_WhenVehicleExists_ReturnsOKWithVehicle()
    {
        _repo.Setup(r => r.GetAsync(_golf.ModelNumber)).ReturnsAsync(_golf);
        var controller = new VehiclesController(_repo.Object);

        // When
        var result = await controller.GetVehicle(1); 
        // Then
        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(_golf, ok.Value);
    }


    [Fact]
    public async Task CreateVehicle_ReturnsCreatedWithVehicle()
    {
        _repo.Setup(r => r.AddAsync(_golf)).ReturnsAsync(_golf);
        var controller = new VehiclesController(_repo.Object);

        // When
        var result = await controller.AddVehicle(_golf); 
        // Then
        var ok = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(_golf, ok.Value);
    }

    
    [Fact]
    public async Task DeleteVehicle_WhenVehicleDoesNotExist_ReturnsNotFound()
    {
        // Given
        var controller = new VehiclesController(_repo.Object);

        // When
        var result = await controller.DeleteVehicle(1); 
        // Then
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task CreateVehicle_WithNegativePrice_ReturnsBadRequest()
    {
        // Given
        var badCar = new VehicleModel { ModelNumber = 2, Brand = "Ford", Type = "Focus", Price = -500 };
        var controller = new VehiclesController(_repo.Object);

        // When
        var result = await controller.AddVehicle(badCar);

        // Then
        Assert.IsType<BadRequestObjectResult>(result);
        _repo.Verify(r => r.AddAsync(It.IsAny<VehicleModel>()), Times.Never);   // nothing saved!
    }
}   

