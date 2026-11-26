using System;
using System.Text;
using CustomAPI.Models;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CustomAPI.Repositories;

public interface IVehicleRepository
{
    public Task<VehicleModel?> GetAsync(int modelNumber);

    public Task<IEnumerable<VehicleModel>> GetAllAsync();

    public Task<VehicleModel?> AddAsync(VehicleModel vehicle);

    public Task<bool> UpdateAsync(VehicleModel vehicle, int modelNumber);

    public Task<bool> DeleteAsync(int modelNumber); 

}

public class VehicleRepository : IVehicleRepository
{
    private List<VehicleModel> vehicles = new();


    public Task<VehicleModel?> GetAsync(int modelNumber) => Task.FromResult<VehicleModel?>(vehicles.FirstOrDefault(v=> v.ModelNumber == modelNumber));

    public Task<IEnumerable<VehicleModel>> GetAllAsync() => Task.FromResult<IEnumerable<VehicleModel>>(vehicles);

    public Task<VehicleModel?> AddAsync(VehicleModel vehicle)
    {
        if(vehicle is not null)
        {
            //give model number here
            vehicles.Add(vehicle);
            return Task.FromResult<VehicleModel?>(vehicle);
        }

        return Task.FromResult<VehicleModel?>(null);
    }

    public Task<bool> UpdateAsync(VehicleModel vehicle, int modelNumber)
    {
        var exists = vehicles.FirstOrDefault<VehicleModel?>(v => v.ModelNumber == modelNumber);

        if(exists is not null)
        {
            exists.Brand = vehicle.Brand;
            exists.Price = vehicle.Price;
            exists.Type = vehicle.Type;
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }


     public Task<bool> DeleteAsync(int modelNumber)
    {
        var exists = vehicles.FirstOrDefault<VehicleModel?>(v => v.ModelNumber == modelNumber);

        if(exists is not null)
        {
            vehicles.Remove(exists);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

}
