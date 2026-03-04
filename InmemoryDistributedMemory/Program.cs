using InmemoryDistributedMemory.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<IProductService, ProductService>(); // Register ProductService with dependency injection
builder.Services.AddScoped<IEmpService, EmployeeService>(); // Register EmployeeService with dependency injection
builder.Services.AddMemoryCache(); // Add in-memory cache services

// Distributed Memory Cache

builder.Services.AddStackExchangeRedisCache(options=>
    {
        options.Configuration = "localhost:6379"; // Redis server configuration 
        options.InstanceName = "app"; // Optional instance name for Redis cache
    }
    
    ); // Add distributed memory cache services

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapGet("/products", async (IProductService service) =>
{
    return await service.GetProductAsync();
});
 
// We can have n number of Get endpoints for different services
// and all of them will will work independently
app.MapGet("/employees", async(IEmpService service)=>
    {
        return await service.GetEmpAsync();
});
app.MapControllers();


app.Run();
