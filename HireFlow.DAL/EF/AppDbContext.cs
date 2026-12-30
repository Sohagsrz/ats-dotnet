using HireFlow.DAL.EF.Models;
using HireFlow.DAL.EF.Seed;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.DAL.EF;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<CandidateProfile> CandidateProfiles { get; set; }
    public DbSet<CandidateProject> CandidateProjects { get; set; }
    public DbSet<CandidateSkill> CandidateSkills { get; set; }
    public DbSet<CandidateEducation> CandidateEducations { get; set; }
    public DbSet<CandidateCertification> CandidateCertifications { get; set; }
    public DbSet<CandidateActivity> CandidateActivities { get; set; }
    public DbSet<CandidateLink> CandidateLinks { get; set; }
    public DbSet<JobApplication> JobApplications { get; set; }
    public DbSet<JobPosting> JobPostings { get; set; }
    public DbSet<JobRequiredSkill> JobRequiredSkills { get; set; }
    public DbSet<Notification> Notifications { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Skill> Skills { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<SystemSetting> SystemSettings { get; set; }
    public DbSet<Interview> Interviews { get; set; }
    public DbSet<CandidateEvaluation> CandidateEvaluations { get; set; }
    public DbSet<JobOffer> JobOffers { get; set; }
    public DbSet<CandidateDecision> CandidateDecisions { get; set; }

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

        modelBuilder.Entity<JobPosting>()
            .HasMany(j => j.RequiredSkills)
            .WithOne(r => r.JobPosting)
            .HasForeignKey(r => r.JobPostingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobApplication>()
            .HasOne<JobPosting>()
            .WithMany(j => j.Applications)
            .HasForeignKey(a => a.JobPostingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobApplication>()
            .HasOne(a => a.CandidateProfile)
            .WithMany()
            .HasForeignKey(a => a.CandidateProfileId);

        modelBuilder.Entity<JobApplication>()
            .HasIndex(a => new { a.JobPostingId, a.CandidateProfileId })
            .IsUnique();

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId);

        modelBuilder.Entity<SystemSetting>()
            .HasIndex(s => s.Key)
            .IsUnique();

        modelBuilder.Entity<Interview>()
            .HasOne(i => i.JobApplication)
            .WithMany()
            .HasForeignKey(i => i.JobApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CandidateEvaluation>()
            .HasOne(e => e.Interview)
            .WithMany()
            .HasForeignKey(e => e.InterviewId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<JobOffer>()
            .Property(o => o.OfferedSalary)
            .HasPrecision(18, 2);

        modelBuilder.Entity<JobOffer>()
            .HasOne(o => o.JobApplication)
            .WithMany()
            .HasForeignKey(o => o.JobApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CandidateDecision>()
            .HasOne(d => d.JobApplication)
            .WithMany()
            .HasForeignKey(d => d.JobApplicationId)
            .OnDelete(DeleteBehavior.Cascade);

        RecruiterDataSeeder.Seed(modelBuilder);
        CandidateDataSeeder.Seed(modelBuilder);
        HiringManagerDataSeeder.Seed(modelBuilder);
    }
}