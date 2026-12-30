using HireFlow.BLL.Mapping;
using HireFlow.BLL.Repository.AI;
using HireFlow.BLL.Repository.Candidate;
using HireFlow.BLL.Repository.HiringManager;
using HireFlow.BLL.Repository.Notification;
using HireFlow.BLL.Repository.Recruiter;
using HireFlow.BLL.Repository.Storage;
using HireFlow.BLL.Repository.User;
using HireFlow.Common.Configuration;
using HireFlow.DAL.EF;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var storageConfigPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "filestorage.json"));
builder.Configuration.AddJsonFile(storageConfigPath, optional: false, reloadOnChange: true);

var fileSettings = builder.Configuration.GetSection("FileStorage").Get<FileStorageSettings>()
    ?? throw new InvalidOperationException("FileStorage configuration section is missing in filestorage.json.");
fileSettings.BaseRootPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, fileSettings.BaseRootPath));

// Add services to the container.
// Database Configuration
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(_ => { }, typeof(CandidateMappingProfile));
builder.Services.AddSingleton(fileSettings);
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICandidateProfileService, CandidateProfileService>();
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();
builder.Services.AddScoped<IApplicantPortalService, ApplicantPortalService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
var geminiSettings = builder.Configuration.GetSection("Gemini").Get<GeminiSettings>() ?? new GeminiSettings();
builder.Services.AddSingleton(geminiSettings);
builder.Services.AddHttpClient<IApplicantAIService, ApplicantAIService>();
builder.Services.AddScoped<IJobBoardService, JobBoardService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IPipelineService, PipelineService>();
builder.Services.AddScoped<IInterviewService, InterviewService>();
builder.Services.AddScoped<ICandidateEvaluationService, CandidateEvaluationService>();
builder.Services.AddScoped<IJobOfferService, JobOfferService>();
builder.Services.AddScoped<ICandidateDecisionService, CandidateDecisionService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthorization();

app.MapControllers();

app.Run();
