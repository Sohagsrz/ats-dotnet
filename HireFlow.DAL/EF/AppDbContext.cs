using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.DAL.EF;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ApplicationUser> Users { get; set; }
    public DbSet<CandidateProfile> CandidateProfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ApplicationUser>().ToTable("AspNetUsers");
        modelBuilder.Entity<ApplicationUser>().Property(user => user.Email).IsRequired();
        modelBuilder.Entity<CandidateProfile>().HasOne(profile => profile.User)
            .WithOne().HasForeignKey<CandidateProfile>(profile => profile.UserId);
        modelBuilder.Entity<CandidateSkill>().HasKey(skill => new { skill.CandidateProfileId, skill.SkillId });
    }
}
