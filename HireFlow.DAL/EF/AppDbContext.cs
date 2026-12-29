using HireFlow.DAL.EF.Models;
using HireFlow.DAL.EF.Seed;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.DAL.EF;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> Users { get; set; }
    public DbSet<CandidateProfile> CandidateProfiles { get; set; }
    public DbSet<CandidateProject> CandidateProjects { get; set; }
    public DbSet<CandidateSkill> CandidateSkills { get; set; }
    public DbSet<CandidateEducation> CandidateEducations { get; set; }
    public DbSet<CandidateCertification> CandidateCertifications { get; set; }
    public DbSet<CandidateActivity> CandidateActivities { get; set; }
    public DbSet<CandidateLink> CandidateLinks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");
        modelBuilder.Entity<ApplicationUser>().Property(user => user.Email).IsRequired();

        modelBuilder.Entity<CandidateProfile>()
            .HasOne(profile => profile.User)
            .WithOne()
            .HasForeignKey<CandidateProfile>(profile => profile.UserId);

        modelBuilder.Entity<CandidateSkill>()
            .HasKey(skill => new { skill.CandidateProfileId, skill.SkillId });

        CandidateDataSeeder.Seed(modelBuilder);
    }
}