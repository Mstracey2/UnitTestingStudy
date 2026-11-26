using CustomAPI.Repositories;
using CustomAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=vehicles.db").LogTo(Console.WriteLine,LogLevel.Information).EnableSensitiveDataLogging());

builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
