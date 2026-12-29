using HireFlow.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.DAL.EF;

public class HireFlowDbContext(DbContextOptions<HireFlowDbContext> options) : DbContext(options)
{
    public DbSet<JobPosting> JobPostings { get; set; }
    public DbSet<JobRequiredSkill> JobRequiredSkills { get; set; }
    public DbSet<JobApplication> JobApplications { get; set; }
}
