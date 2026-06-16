using DirectoryService.Application;
using DirectoryService.Application.CreatePosition;
using DirectoryService.Domain.LocationsContext;
using DirectoryService.Domain.LocationsContext.ValueObjects;
using DirectoryService.Domain.Positions;
using DirectoryService.Domain.Positions.ValueObjects;
using DirectoryService.Domain.Shared;
using Infrastructure.PostgreSQL;
using Microsoft.AspNetCore.Mvc;
using WebApi2;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddScoped<ApplicationDbContext>();
builder.Services.AddScoped<IPositionRepository, PositionRepository>();
builder.Services.AddScoped<LocationRepository, LocationRepository>();
builder.Services.AddScoped<CreatePositionHandler>();
builder.Services.AddScoped<CreateLocationHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<DirectoryService.Application.CreatePosition.RenamePositionHandler>();    
builder.Services.AddScoped<DirectoryService.Application.CreateLocation.UpdateLocationHandler>();
builder.Services.AddScoped<DeletePositionHandler>();
builder.Services.AddScoped<DirectoryService.Application.CreateLocation.DeleteLocationHandler>();   // новый
builder.Services.AddScoped<DeleteDepartmentHandler>();


WebApplication app = builder.Build();

using (IServiceScope scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    
}

LocationStorage.InitializeStorage();
PositionStorage.InitializeStorage();

app.UseSwagger();
app.UseSwaggerUI();
app.MapSwagger();

app.MapControllers();

app.Run();
