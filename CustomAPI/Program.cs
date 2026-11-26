using CustomAPI.Repositories;
using CustomAPI.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<IVehicleRepository, SqlVehicleRepository>();

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite("Data Source=vehicles.db").LogTo(Console.WriteLine,LogLevel.Information).EnableSensitiveDataLogging());

builder.Services.AddControllers();

var app = builder.Build();

// Create vehicles.db and apply any pending migrations, so a fresh clone runs without extra setup.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
