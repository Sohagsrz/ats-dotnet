using HireFlow.Common.Enums;
using HireFlow.DAL.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace HireFlow.DAL.EF.Seed
{
    public static class CandidateDataSeeder
    {
        private static readonly DateTime SeedDate = new DateTime(2026, 12, 20, 0, 0, 0, DateTimeKind.Utc);

        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApplicationUser>().HasData(
                new ApplicationUser
                {
                    Id = "seed-candidate-1",
                    UserName = "tanvir.ahmed@example.com.bd",
                    NormalizedUserName = "TANVIR.AHMED@EXAMPLE.COM.BD",
                    Email = "tanvir.ahmed@example.com.bd",
                    NormalizedEmail = "TANVIR.AHMED@EXAMPLE.COM.BD",
                    EmailConfirmed = true,
                    FullName = "Tanvir Ahmed",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    SecurityStamp = "seed-stamp-candidate-1",
                    ConcurrencyStamp = "seed-concurrency-candidate-1"
                },
                new ApplicationUser
                {
                    Id = "seed-candidate-2",
                    UserName = "nusrat.jahan@example.com.bd",
                    NormalizedUserName = "NUSRAT.JAHAN@EXAMPLE.COM.BD",
                    Email = "nusrat.jahan@example.com.bd",
                    NormalizedEmail = "NUSRAT.JAHAN@EXAMPLE.COM.BD",
                    EmailConfirmed = true,
                    FullName = "Nusrat Jahan",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    SecurityStamp = "seed-stamp-candidate-2",
                    ConcurrencyStamp = "seed-concurrency-candidate-2"
                },
                new ApplicationUser
                {
                    Id = "seed-candidate-3",
                    UserName = "farhan.kabir@example.com.bd",
                    NormalizedUserName = "FARHAN.KABIR@EXAMPLE.COM.BD",
                    Email = "farhan.kabir@example.com.bd",
                    NormalizedEmail = "FARHAN.KABIR@EXAMPLE.COM.BD",
                    EmailConfirmed = true,
                    FullName = "Farhan Kabir",
                    IsActive = true,
                    CreatedAt = SeedDate,
                    SecurityStamp = "seed-stamp-candidate-3",
                    ConcurrencyStamp = "seed-concurrency-candidate-3"
                }
            );

            modelBuilder.Entity<CandidateProfile>().HasData(
                new CandidateProfile
                {
                    Id = 1,
                    UserId = "seed-candidate-1",
                    Phone = "+8801711223344",
                    BirthDate = new DateTime(1999, 5, 14),
                    Address = "House 14, Road 7, Dhanmondi, Dhaka 1209",
                    ExperienceYears = 3,
                    PortfolioUrl = "https://tanvirahmed.dev",
                    LinkedInUrl = "https://linkedin.com/in/tanvir-ahmed-bd",
                    ProfilePhotoPath = "/uploads/photos/profilephoto_1_20261220_000000.png",
                    UpdatedAt = SeedDate
                },
                new CandidateProfile
                {
                    Id = 2,
                    UserId = "seed-candidate-2",
                    Phone = "+8801819334455",
                    BirthDate = new DateTime(2000, 9, 22),
                    Address = "Flat 4B, Nasirabad Housing Society, Chattogram 4209",
                    ExperienceYears = 2,
                    PortfolioUrl = "https://nusratjahan.dev",
                    LinkedInUrl = "https://linkedin.com/in/nusrat-jahan-ctg",
                    ProfilePhotoPath = "/uploads/photos/profilephoto_2_20261220_000000.png",
                    UpdatedAt = SeedDate
                },
                new CandidateProfile
                {
                    Id = 3,
                    UserId = "seed-candidate-3",
                    Phone = "+8801912445566",
                    BirthDate = new DateTime(2003, 1, 10),
                    Address = "House 22, Block C, Bashundhara R/A, Dhaka 1229",
                    ExperienceYears = 0,
                    LinkedInUrl = "https://linkedin.com/in/farhan-kabir-bd",
                    ProfilePhotoPath = "/uploads/photos/profilephoto_3_20261220_000000.png",
                    UpdatedAt = SeedDate
                }
            );

            modelBuilder.Entity<CandidateLink>().HasData(
                new CandidateLink
                {
                    Id = 1,
                    CandidateProfileId = 1,
                    Name = "GitHub",
                    Url = "https://github.com/tanvir-ahmed-bd"
                },
                new CandidateLink
                {
                    Id = 2,
                    CandidateProfileId = 2,
                    Name = "GitHub",
                    Url = "https://github.com/nusrat-jahan-dev"
                },
                new CandidateLink
                {
                    Id = 3,
                    CandidateProfileId = 3,
                    Name = "GitHub",
                    Url = "https://github.com/farhan-kabir-cs"
                }
            );

            modelBuilder.Entity<CandidateSkill>().HasData(
                new CandidateSkill { CandidateProfileId = 1, SkillId = 1 },
                new CandidateSkill { CandidateProfileId = 1, SkillId = 2 },
                new CandidateSkill { CandidateProfileId = 1, SkillId = 3 },
                new CandidateSkill { CandidateProfileId = 1, SkillId = 4 },
                new CandidateSkill { CandidateProfileId = 2, SkillId = 2 },
                new CandidateSkill { CandidateProfileId = 2, SkillId = 5 },
                new CandidateSkill { CandidateProfileId = 2, SkillId = 6 },
                new CandidateSkill { CandidateProfileId = 3, SkillId = 1 },
                new CandidateSkill { CandidateProfileId = 3, SkillId = 3 }
            );

            modelBuilder.Entity<CandidateProject>().HasData(
                new CandidateProject
                {
                    Id = 1,
                    CandidateProfileId = 1,
                    Name = "Pathao-Style Delivery Tracker API",
                    Description = "Built a RESTful ASP.NET Core Web API with SQL Server for tracking parcel dispatch and rider status across Dhaka zones."
                },
                new CandidateProject
                {
                    Id = 2,
                    CandidateProfileId = 1,
                    Name = "Sheba Ledger",
                    Description = "Developed an SME billing and VAT invoicing dashboard using ASP.NET Core MVC and Entity Framework Core."
                },
                new CandidateProject
                {
                    Id = 3,
                    CandidateProfileId = 2,
                    Name = "Chattogram Blood Bank Portal",
                    Description = "Designed a responsive donor search and emergency request portal connecting verified donors in Chattogram."
                },
                new CandidateProject
                {
                    Id = 4,
                    CandidateProfileId = 2,
                    Name = "BazarTrack",
                    Description = "Created a daily grocery price comparison web app for local markets with chart visualizations."
                },
                new CandidateProject
                {
                    Id = 5,
                    CandidateProfileId = 3,
                    Name = "Campus Bus Seat & Route Manager",
                    Description = "Built an ASP.NET Core MVC app allowing university students to view real-time shuttle schedules and reserve seats."
                }
            );

            modelBuilder.Entity<CandidateEducation>().HasData(
                new CandidateEducation
                {
                    Id = 1,
                    CandidateProfileId = 1,
                    DegreeName = "B.Sc. in Computer Science & Engineering",
                    Institution = "American International University-Bangladesh (AIUB)",
                    Result = "CGPA 3.78/4.00",
                    PassingYear = 2023,
                    Duration = "4 years"
                },
                new CandidateEducation
                {
                    Id = 2,
                    CandidateProfileId = 2,
                    DegreeName = "B.Sc. in Computer Science & Engineering",
                    Institution = "Chittagong University of Engineering & Technology (CUET)",
                    Result = "CGPA 3.84/4.00",
                    PassingYear = 2024,
                    Duration = "4 years"
                },
                new CandidateEducation
                {
                    Id = 3,
                    CandidateProfileId = 3,
                    DegreeName = "B.Sc. in Software Engineering",
                    Institution = "BRAC University",
                    Result = "CGPA 3.65/4.00",
                    PassingYear = 2026,
                    Duration = "4 years"
                }
            );

            modelBuilder.Entity<CandidateCertification>().HasData(
                new CandidateCertification
                {
                    Id = 1,
                    CandidateProfileId = 1,
                    Name = "Microsoft Certified: Azure Fundamentals (AZ-900)",
                    Provider = "Microsoft",
                    VerificationLink = "https://learn.microsoft.com/en-us/credentials/certifications/azure-fundamentals/"
                },
                new CandidateCertification
                {
                    Id = 2,
                    CandidateProfileId = 2,
                    Name = "Meta Front-End Developer Certificate",
                    Provider = "Coursera",
                    VerificationLink = "https://www.coursera.org/professional-certificates/meta-front-end-developer"
                }
            );

            modelBuilder.Entity<CandidateActivity>().HasData(
                new CandidateActivity
                {
                    Id = 1,
                    CandidateProfileId = 1,
                    Description = "Mentored junior students in the AIUB Computer Club competitive programming track."
                },
                new CandidateActivity
                {
                    Id = 2,
                    CandidateProfileId = 2,
                    Description = "Organized the annual Women in Tech workshop at CUET."
                },
                new CandidateActivity
                {
                    Id = 3,
                    CandidateProfileId = 3,
                    Description = "Volunteer coordinator for the Dhaka University Inter-University Hackathon 2025."
                }
            );

            modelBuilder.Entity<JobApplication>().HasData(
                new JobApplication
                {
                    Id = 1,
                    JobPostingId = 1,
                    CandidateProfileId = 1,
                    SubmissionStatus = CandidateApplicationStatus.Send,
                    CurrentStage = ApplicationStage.Shortlisted,
                    ApplicationStatement = "I am excited to apply for the Software Engineer (.NET) role. Over the past three years building ASP.NET Core Web APIs and SQL Server applications in Dhaka, I have focused on writing clean, maintainable backend services. Delivering parcel-tracking and SME billing platforms taught me how to design reliable APIs, optimize database queries, and collaborate effectively with product teams. I am eager to bring that experience to your engineering team and contribute from day one.",
                    ResumeFilePath = "/uploads/resumes/cv_1_20261220_000000.pdf",
                    ResumeFileName = "cv_1_20261220_000000.pdf",
                    RecruiterNotes = "Strong ASP.NET Core and SQL Server background. Shortlisted for technical interview.",
                    AppliedAt = SeedDate,
                    UpdatedAt = SeedDate
                },
                new JobApplication
                {
                    Id = 2,
                    JobPostingId = 2,
                    CandidateProfileId = 2,
                    SubmissionStatus = CandidateApplicationStatus.Draft,
                    CurrentStage = null,
                    ApplicationStatement = "Draft statement for the Full-Stack Developer position.",
                    ResumeFilePath = null,
                    ResumeFileName = null,
                    AppliedAt = null,
                    UpdatedAt = SeedDate
                },
                new JobApplication
                {
                    Id = 3,
                    JobPostingId = 1,
                    CandidateProfileId = 3,
                    SubmissionStatus = CandidateApplicationStatus.Send,
                    CurrentStage = ApplicationStage.Applied,
                    ApplicationStatement = "As a recent Software Engineering graduate from BRAC University, I want to launch my career with your team. During my studies, I built an ASP.NET Core MVC campus shuttle manager and volunteered at inter-university hackathons, which strengthened my problem-solving and teamwork skills. I am comfortable with C#, Entity Framework Core, and REST APIs, and I learn new tools quickly. Joining this role would let me contribute energetically while growing under experienced engineers.",
                    ResumeFilePath = "/uploads/resumes/cv_3_20261220_000000.pdf",
                    ResumeFileName = "cv_3_20261220_000000.pdf",
                    AppliedAt = SeedDate,
                    UpdatedAt = SeedDate
                }
            );

            modelBuilder.Entity<Notification>().HasData(
                new Notification
                {
                    Id = 1,
                    UserId = "seed-candidate-1",
                    Message = "Your application for Job #1 has been shortlisted.",
                    IsRead = false,
                    CreatedAt = SeedDate
                },
                new Notification
                {
                    Id = 2,
                    UserId = "seed-candidate-2",
                    Message = "Your draft application for Job #2 is waiting to be submitted.",
                    IsRead = false,
                    CreatedAt = SeedDate
                },
                new Notification
                {
                    Id = 3,
                    UserId = "seed-candidate-3",
                    Message = "Your application for Job #1 has been received.",
                    IsRead = true,
                    CreatedAt = SeedDate
                }
            );
        }
    }
}
