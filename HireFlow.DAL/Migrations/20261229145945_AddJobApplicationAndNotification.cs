using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HireFlow.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddJobApplicationAndNotification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "JobApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    JobPostingId = table.Column<int>(type: "int", nullable: false),
                    CandidateProfileId = table.Column<int>(type: "int", nullable: false),
                    SubmissionStatus = table.Column<int>(type: "int", nullable: false),
                    CurrentStage = table.Column<int>(type: "int", nullable: true),
                    ApplicationStatement = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    ResumeFilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ResumeFileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    RecruiterNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AppliedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobApplications_CandidateProfiles_CandidateProfileId",
                        column: x => x.CandidateProfileId,
                        principalTable: "CandidateProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Notifications_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "JobApplications",
                columns: new[] { "Id", "ApplicationStatement", "AppliedAt", "CandidateProfileId", "CurrentStage", "JobPostingId", "RecruiterNotes", "ResumeFileName", "ResumeFilePath", "SubmissionStatus", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "I am excited to apply for the Software Engineer (.NET) role. Over the past three years building ASP.NET Core Web APIs and SQL Server applications in Dhaka, I have focused on writing clean, maintainable backend services. Delivering parcel-tracking and SME billing platforms taught me how to design reliable APIs, optimize database queries, and collaborate effectively with product teams. I am eager to bring that experience to your engineering team and contribute from day one.", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), 1, 2, 1, "Strong ASP.NET Core and SQL Server background. Shortlisted for technical interview.", "cv_1_20261220_000000.pdf", "/uploads/resumes/cv_1_20261220_000000.pdf", 2, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Draft statement for the Full-Stack Developer position.", null, 2, null, 2, null, null, null, 1, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "As a recent Software Engineering graduate from BRAC University, I want to launch my career with your team. During my studies, I built an ASP.NET Core MVC campus shuttle manager and volunteered at inter-university hackathons, which strengthened my problem-solving and teamwork skills. I am comfortable with C#, Entity Framework Core, and REST APIs, and I learn new tools quickly. Joining this role would let me contribute energetically while growing under experienced engineers.", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), 3, 0, 1, null, "cv_3_20261220_000000.pdf", "/uploads/resumes/cv_3_20261220_000000.pdf", 2, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "Notifications",
                columns: new[] { "Id", "CreatedAt", "IsRead", "Message", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), false, "Your application for Job #1 has been shortlisted.", "seed-candidate-1" },
                    { 2, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), false, "Your draft application for Job #2 is waiting to be submitted.", "seed-candidate-2" },
                    { 3, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), true, "Your application for Job #1 has been received.", "seed-candidate-3" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_CandidateProfileId",
                table: "JobApplications",
                column: "CandidateProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_JobPostingId_CandidateProfileId",
                table: "JobApplications",
                columns: new[] { "JobPostingId", "CandidateProfileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_UserId",
                table: "Notifications",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "JobApplications");

            migrationBuilder.DropTable(
                name: "Notifications");
        }
    }
}
