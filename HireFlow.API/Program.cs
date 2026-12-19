using Microsoft.EntityFrameworkCore;
using HireFlow.DAL.EF;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Database Configuration
builder.Services.AddDbContext<HireFlowDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
