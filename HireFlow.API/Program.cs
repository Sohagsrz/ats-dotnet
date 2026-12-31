using HireFlow.BLL.Mapping;
using HireFlow.BLL.Repository.Admin;
using HireFlow.BLL.Repository.AI;
using HireFlow.BLL.Repository.Auth;
using HireFlow.BLL.Repository.Candidate;
using HireFlow.BLL.Repository.HiringManager;
using HireFlow.BLL.Repository.Notification;
using HireFlow.BLL.Repository.Recruiter;
using HireFlow.BLL.Repository.Storage;
using HireFlow.BLL.Repository.User;
using HireFlow.Common.Configuration;
using HireFlow.DAL.EF;
using HireFlow.DAL.EF.Models;
using HireFlow.DAL.EF.Seed;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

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

builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"] ?? "HireFlowSuperSecretDevelopmentKey_ChangeInProduction_2026!";
var jwtIssuer = jwtSection["Issuer"] ?? "HireFlow.API";
var jwtAudience = jwtSection["Audience"] ?? "HireFlow.Clients";

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(_ => { }, typeof(CandidateMappingProfile));
builder.Services.AddSingleton(fileSettings);
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ICandidateProfileService, CandidateProfileService>();
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();
builder.Services.AddScoped<IApplicantPortalService, ApplicantPortalService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
var geminiSettings = builder.Configuration.GetSection("Gemini").Get<GeminiSettings>() ?? new GeminiSettings();
builder.Services.AddSingleton(geminiSettings);
builder.Services.AddHttpClient<IApplicantAIService, ApplicantAIService>();
builder.Services.AddHttpClient<IAIService, AIService>();
builder.Services.AddScoped<IJobBoardService, JobBoardService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<IPipelineService, PipelineService>();
builder.Services.AddScoped<IInterviewService, InterviewService>();
builder.Services.AddScoped<ICandidateEvaluationService, CandidateEvaluationService>();
builder.Services.AddScoped<IJobOfferService, JobOfferService>();
builder.Services.AddScoped<ICandidateDecisionService, CandidateDecisionService>();

var app = builder.Build();

await DbInitializer.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
