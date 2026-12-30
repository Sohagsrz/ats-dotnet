using Microsoft.EntityFrameworkCore;
using HireFlow.DAL.EF;
using HireFlow.BLL.Services.Interfaces;
using HireFlow.BLL.Services.Implementations;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Database Configuration
builder.Services.AddDbContext<HireFlowDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Register Business Services
builder.Services.AddScoped<IInterviewService, InterviewService>();

builder.Services.AddScoped<ICandidateEvaluationService, CandidateEvaluationService>();

builder.Services.AddScoped<IJobOfferService, JobOfferService>();
builder.Services.AddScoped<ICandidateDecisionService, CandidateDecisionService>();
// Add Controllers
builder.Services.AddControllers();
// OpenAPI
builder.Services.AddOpenApi();
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();