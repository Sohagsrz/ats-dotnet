using HireFlow.BLL.Services;
using Microsoft.EntityFrameworkCore;
using HireFlow.DAL.EF;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Database Configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<CandidateProfileService>();
builder.Services.AddSingleton(new ResumeStorage(
    builder.Configuration["ResumeStoragePath"] ?? Path.GetFullPath(Path.Combine(
        builder.Environment.ContentRootPath, "..", "HireFlow.API", "wwwroot", "uploads", "resumes"))));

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
