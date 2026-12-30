using Microsoft.EntityFrameworkCore;
using HireFlow.DAL.Entities;

namespace HireFlow.DAL.EF;

public class HireFlowDbContext : DbContext
{
    public HireFlowDbContext(
        DbContextOptions<HireFlowDbContext> options)
        : base(options)
    {
    }

    public DbSet<Interview> Interviews { get; set; }
    public DbSet<CandidateEvaluation> CandidateEvaluations { get; set; }
    public DbSet<JobOffer> JobOffers { get; set; }
    public DbSet<CandidateDecision> CandidateDecisions { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<JobOffer>()
            .Property(x => x.OfferedSalary)
            .HasPrecision(18, 2);
    }
}
