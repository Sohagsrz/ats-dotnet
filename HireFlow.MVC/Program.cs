using HireFlow.BLL.Services;
using Microsoft.EntityFrameworkCore;
using HireFlow.DAL.EF;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<CandidateProfileService>();
builder.Services.AddSingleton(new ResumeStorage(
    builder.Configuration["ResumeStoragePath"] ?? Path.GetFullPath(Path.Combine(
        builder.Environment.ContentRootPath, "..", "HireFlow.API", "wwwroot", "uploads", "resumes"))));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
