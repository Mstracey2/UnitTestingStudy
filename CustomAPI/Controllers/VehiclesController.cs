using CustomAPI.Models;
using CustomAPI.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiclesController(IVehicleRepository vehicleRepo) : ControllerBase
    {
         [HttpGet("{modelNumber}")] 
        public async Task<ActionResult> GetVehicle(int modelNumber)
        {
            VehicleModel? vehicle = await vehicleRepo.GetAsync(modelNumber);

            if (vehicle is not null)
            {
                return Ok(vehicle);
            }
            return  NotFound();

        }

        [HttpGet("GetAllVehicles")]
        public async Task<ActionResult> GetAllVehicles()
        {
            IEnumerable<VehicleModel> vehicles = await vehicleRepo.GetAllAsync();
            List<VehicleModel> vehiclesList = vehicles.ToList();

            return Ok(vehiclesList);

        }

         [HttpPost]    
        public async Task<ActionResult> AddVehicle(VehicleModel vehicle)
        {
            if(vehicle.Price < 0)
            {
                return BadRequest("Price Cannot Be Negative");
            }
            
                await vehicleRepo.AddAsync(vehicle);
                return CreatedAtAction(nameof(GetVehicle),
                new { modelNumber = vehicle.ModelNumber }, vehicle);
        }

        [HttpPut("{modelNumber}")]
        public async Task<ActionResult> UpdateVehicle(VehicleModel vehicle, int modelNumber)
        {
            if(vehicle is not null)
            {
                bool success = await vehicleRepo.UpdateAsync(vehicle, modelNumber);
                if (success)
                {
                    return Ok(vehicle);
                }
                return NotFound();
                
            }
            return NotFound();
        }

        [HttpDelete("{modelNumber}")]
         public async Task<ActionResult> DeleteVehicle(int modelNumber)
        {
                bool success = await vehicleRepo.DeleteAsync(modelNumber);
                if (success)
                {
                    return Ok(true);
                }

            return NotFound();
        }


    }
}
