using HireFlow.API.Mapper;
using HireFlow.BLL.Repositories;
using HireFlow.DAL.EF;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

// Scalar's static file provider requires this generated directory to exist.
Directory.CreateDirectory(Path.Combine(AppContext.BaseDirectory, "jsmodules"));

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IPipelineService, PipelineService>();
builder.Services.AddAutoMapper(config => config.AddMaps(typeof(MappingProfile).Assembly));
builder.Services.AddDbContext<HireFlowDbContext>(options
    => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
