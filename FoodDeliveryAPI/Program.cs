using FoodDeliveryAPI.Data;
using FoodDeliveryAPI.Middleware;
using FoodDeliveryAPI.Repositories.Implementations;
using FoodDeliveryAPI.Repositories.Interfaces;
using FoodDeliveryAPI.Services.Implementations;
using FoodDeliveryAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//DB
builder.Services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("FoodDb"));

//Services
builder.Services.AddScoped<IOrderRepository,OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

//Middleware
app.UseMiddleware<ExceptionMiddleware>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
