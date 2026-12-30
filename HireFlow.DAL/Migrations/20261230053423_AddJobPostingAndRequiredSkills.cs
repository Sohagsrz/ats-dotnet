using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HireFlow.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddJobPostingAndRequiredSkills : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobPostings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Requirements = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    DepartmentId = table.Column<int>(type: "int", nullable: false),
                    RecruiterId = table.Column<int>(type: "int", nullable: false),
                    HiringManagerId = table.Column<int>(type: "int", nullable: true),
                    SalaryMin = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    SalaryMax = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Location = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    JobType = table.Column<int>(type: "int", nullable: false),
                    Deadline = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobPostings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "JobRequiredSkills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobPostingId = table.Column<int>(type: "int", nullable: false),
                    SkillId = table.Column<int>(type: "int", nullable: false),
                    IsMandatory = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobRequiredSkills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobRequiredSkills_JobPostings_JobPostingId",
                        column: x => x.JobPostingId,
                        principalTable: "JobPostings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "JobPostings",
                columns: new[] { "Id", "CreatedAt", "Deadline", "DepartmentId", "Description", "HiringManagerId", "JobType", "Location", "RecruiterId", "Requirements", "SalaryMax", "SalaryMin", "Status", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 15, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Build and scale high-throughput ASP.NET Core Web APIs for fintech and logistics partners across Bangladesh.", 2, 0, "Dhaka", 1, "2+ years of experience with C#, ASP.NET Core, Entity Framework Core, and SQL Server. Strong understanding of 3-tier architecture and RESTful API design.", 110000m, 75000m, 1, "Software Engineer (.NET)" },
                    { 2, new DateTime(2026, 12, 19, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 2, 28, 0, 0, 0, 0, DateTimeKind.Utc), 2, "Develop customer-facing portals and internal dashboards connecting React frontends with ASP.NET Core APIs.", 2, 0, "Chattogram", 1, "1-3 years of experience with ASP.NET Core, modern JavaScript, and React. Experience building responsive web UIs.", 90000m, 60000m, 1, "Full-Stack Developer (ASP.NET Core & React)" },
                    { 3, new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 3, 10, 0, 0, 0, 0, DateTimeKind.Utc), 1, "Join our Dhaka engineering squad to build internal microservices, write clean EF Core queries, and ship new API endpoints.", 2, 0, "Dhaka", 1, "B.Sc. in CSE/SE (fresh graduates welcome). Solid fundamentals in C#, ASP.NET Core MVC/API, and relational databases.", 55000m, 40000m, 1, "Junior Backend Engineer (.NET)" },
                    { 4, new DateTime(2026, 12, 25, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 31, 0, 0, 0, 0, DateTimeKind.Utc), 3, "3-month paid remote internship working alongside senior engineers on .NET data pipelines and internal tools.", 2, 3, "Remote", 1, "Final-year CSE/SE student or recent graduate familiar with C# and SQL Server.", 25000m, 15000m, 1, "Software Engineering Intern" }
                });

            migrationBuilder.InsertData(
                table: "JobRequiredSkills",
                columns: new[] { "Id", "IsMandatory", "JobPostingId", "SkillId" },
                values: new object[,]
                {
                    { 1, true, 1, 1 },
                    { 2, true, 1, 2 },
                    { 3, true, 1, 3 },
                    { 4, false, 1, 4 },
                    { 5, true, 2, 2 },
                    { 6, true, 2, 5 },
                    { 7, true, 2, 6 },
                    { 8, true, 3, 1 },
                    { 9, true, 3, 2 },
                    { 10, false, 3, 3 },
                    { 11, true, 4, 1 },
                    { 12, false, 4, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobRequiredSkills_JobPostingId",
                table: "JobRequiredSkills",
                column: "JobPostingId");

            migrationBuilder.AddForeignKey(
                name: "FK_JobApplications_JobPostings_JobPostingId",
                table: "JobApplications",
                column: "JobPostingId",
                principalTable: "JobPostings",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_JobApplications_JobPostings_JobPostingId",
                table: "JobApplications");

            migrationBuilder.DropTable(
                name: "JobRequiredSkills");

            migrationBuilder.DropTable(
                name: "JobPostings");
        }
    }
}
