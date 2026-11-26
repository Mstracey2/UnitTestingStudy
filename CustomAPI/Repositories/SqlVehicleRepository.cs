using System;
using CustomAPI.Data;
using CustomAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomAPI.Repositories;

public class SqlVehicleRepository(AppDbContext dbContext) : IVehicleRepository
{

     public async Task<VehicleModel?> GetAsync(int modelNumber) => await dbContext.Vehicles.FindAsync(modelNumber);

    public async Task<IEnumerable<VehicleModel>> GetAllAsync() => await dbContext.Vehicles.ToListAsync();

    public async Task<VehicleModel?> AddAsync(VehicleModel vehicle)
    {
        if(vehicle is not null)
        {
            //give model number here
            dbContext.Vehicles.Add(vehicle);
            await dbContext.SaveChangesAsync();
            return vehicle;
        } 

       return await Task.FromResult<VehicleModel?>(null);
    }

    public async Task<bool> UpdateAsync(VehicleModel vehicle, int modelNumber)
    {
        var exists = await dbContext.Vehicles.FindAsync(modelNumber);

        if(exists is not null)
        {
            exists.Brand = vehicle.Brand;
            exists.Price = vehicle.Price;
            exists.Type = vehicle.Type;
            await dbContext.SaveChangesAsync();
            return true;
        }
        return false;
    }


     public async Task<bool> DeleteAsync(int modelNumber)
    {
        var exists = await dbContext.Vehicles.FindAsync(modelNumber);

        if(exists is not null)
        {
            dbContext.Vehicles.Remove(exists);
            await dbContext.SaveChangesAsync();
            return  true;
        }
        return true;
    }

}
