using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HireFlow.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SeedBangladeshiCandidates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CandidateActivity_CandidateProfiles_CandidateProfileId",
                table: "CandidateActivity");

            migrationBuilder.DropForeignKey(
                name: "FK_CandidateCertification_CandidateProfiles_CandidateProfileId",
                table: "CandidateCertification");

            migrationBuilder.DropForeignKey(
                name: "FK_CandidateEducation_CandidateProfiles_CandidateProfileId",
                table: "CandidateEducation");

            migrationBuilder.DropForeignKey(
                name: "FK_CandidateProject_CandidateProfiles_CandidateProfileId",
                table: "CandidateProject");

            migrationBuilder.DropForeignKey(
                name: "FK_CandidateSkill_CandidateProfiles_CandidateProfileId",
                table: "CandidateSkill");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateSkill",
                table: "CandidateSkill");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateProject",
                table: "CandidateProject");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateEducation",
                table: "CandidateEducation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateCertification",
                table: "CandidateCertification");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateActivity",
                table: "CandidateActivity");

            migrationBuilder.DropColumn(
                name: "ApplicationStatement",
                table: "CandidateProfiles");

            migrationBuilder.DropColumn(
                name: "ResumeFileName",
                table: "CandidateProfiles");

            migrationBuilder.DropColumn(
                name: "ResumeFilePath",
                table: "CandidateProfiles");

            migrationBuilder.RenameTable(
                name: "CandidateSkill",
                newName: "CandidateSkills");

            migrationBuilder.RenameTable(
                name: "CandidateProject",
                newName: "CandidateProjects");

            migrationBuilder.RenameTable(
                name: "CandidateEducation",
                newName: "CandidateEducations");

            migrationBuilder.RenameTable(
                name: "CandidateCertification",
                newName: "CandidateCertifications");

            migrationBuilder.RenameTable(
                name: "CandidateActivity",
                newName: "CandidateActivities");

            migrationBuilder.RenameIndex(
                name: "IX_CandidateProject_CandidateProfileId",
                table: "CandidateProjects",
                newName: "IX_CandidateProjects_CandidateProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_CandidateEducation_CandidateProfileId",
                table: "CandidateEducations",
                newName: "IX_CandidateEducations_CandidateProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_CandidateCertification_CandidateProfileId",
                table: "CandidateCertifications",
                newName: "IX_CandidateCertifications_CandidateProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_CandidateActivity_CandidateProfileId",
                table: "CandidateActivities",
                newName: "IX_CandidateActivities_CandidateProfileId");

            migrationBuilder.AlterColumn<string>(
                name: "ProfilePhotoPath",
                table: "CandidateProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "CandidateProfiles",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "CandidateProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "LinkedInUrl",
                table: "CandidateProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PortfolioUrl",
                table: "CandidateProfiles",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "CandidateProjects",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "CandidateProjects",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Result",
                table: "CandidateEducations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Institution",
                table: "CandidateEducations",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Duration",
                table: "CandidateEducations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DegreeName",
                table: "CandidateEducations",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "VerificationLink",
                table: "CandidateCertifications",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "CandidateCertifications",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "CandidateCertifications",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "CandidateActivities",
                type: "nvarchar(2500)",
                maxLength: 2500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateSkills",
                table: "CandidateSkills",
                columns: new[] { "CandidateProfileId", "SkillId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateProjects",
                table: "CandidateProjects",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateEducations",
                table: "CandidateEducations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateCertifications",
                table: "CandidateCertifications",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateActivities",
                table: "CandidateActivities",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "CandidateLinks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CandidateProfileId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CandidateLinks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CandidateLinks_CandidateProfiles_CandidateProfileId",
                        column: x => x.CandidateProfileId,
                        principalTable: "CandidateProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedAt", "Email", "EmailConfirmed", "FullName", "IsActive", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "seed-candidate-1", 0, "seed-concurrency-candidate-1", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), "tanvir.ahmed@example.com.bd", true, "Tanvir Ahmed", true, false, null, "TANVIR.AHMED@EXAMPLE.COM.BD", "TANVIR.AHMED@EXAMPLE.COM.BD", null, null, false, "seed-stamp-candidate-1", false, "tanvir.ahmed@example.com.bd" },
                    { "seed-candidate-2", 0, "seed-concurrency-candidate-2", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), "nusrat.jahan@example.com.bd", true, "Nusrat Jahan", true, false, null, "NUSRAT.JAHAN@EXAMPLE.COM.BD", "NUSRAT.JAHAN@EXAMPLE.COM.BD", null, null, false, "seed-stamp-candidate-2", false, "nusrat.jahan@example.com.bd" },
                    { "seed-candidate-3", 0, "seed-concurrency-candidate-3", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), "farhan.kabir@example.com.bd", true, "Farhan Kabir", true, false, null, "FARHAN.KABIR@EXAMPLE.COM.BD", "FARHAN.KABIR@EXAMPLE.COM.BD", null, null, false, "seed-stamp-candidate-3", false, "farhan.kabir@example.com.bd" }
                });

            migrationBuilder.InsertData(
                table: "CandidateProfiles",
                columns: new[] { "Id", "Address", "BirthDate", "ExperienceYears", "LinkedInUrl", "Phone", "PortfolioUrl", "ProfilePhotoPath", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, "House 14, Road 7, Dhanmondi, Dhaka 1209", new DateTime(1999, 5, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "https://linkedin.com/in/tanvir-ahmed-bd", "+8801711223344", "https://tanvirahmed.dev", "/uploads/photos/profilephoto_1_20261220_000000.png", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), "seed-candidate-1" },
                    { 2, "Flat 4B, Nasirabad Housing Society, Chattogram 4209", new DateTime(2000, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "https://linkedin.com/in/nusrat-jahan-ctg", "+8801819334455", "https://nusratjahan.dev", "/uploads/photos/profilephoto_2_20261220_000000.png", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), "seed-candidate-2" },
                    { 3, "House 22, Block C, Bashundhara R/A, Dhaka 1229", new DateTime(2003, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, "https://linkedin.com/in/farhan-kabir-bd", "+8801912445566", null, "/uploads/photos/profilephoto_3_20261220_000000.png", new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Utc), "seed-candidate-3" }
                });

            migrationBuilder.InsertData(
                table: "CandidateActivities",
                columns: new[] { "Id", "CandidateProfileId", "Description" },
                values: new object[,]
                {
                    { 1, 1, "Mentored junior students in the AIUB Computer Club competitive programming track." },
                    { 2, 2, "Organized the annual Women in Tech workshop at CUET." },
                    { 3, 3, "Volunteer coordinator for the Dhaka University Inter-University Hackathon 2025." }
                });

            migrationBuilder.InsertData(
                table: "CandidateCertifications",
                columns: new[] { "Id", "CandidateProfileId", "Name", "Provider", "VerificationLink" },
                values: new object[,]
                {
                    { 1, 1, "Microsoft Certified: Azure Fundamentals (AZ-900)", "Microsoft", "https://learn.microsoft.com/en-us/credentials/certifications/azure-fundamentals/" },
                    { 2, 2, "Meta Front-End Developer Certificate", "Coursera", "https://www.coursera.org/professional-certificates/meta-front-end-developer" }
                });

            migrationBuilder.InsertData(
                table: "CandidateEducations",
                columns: new[] { "Id", "CandidateProfileId", "DegreeName", "Duration", "Institution", "PassingYear", "Result" },
                values: new object[,]
                {
                    { 1, 1, "B.Sc. in Computer Science & Engineering", "4 years", "American International University-Bangladesh (AIUB)", 2023, "CGPA 3.78/4.00" },
                    { 2, 2, "B.Sc. in Computer Science & Engineering", "4 years", "Chittagong University of Engineering & Technology (CUET)", 2024, "CGPA 3.84/4.00" },
                    { 3, 3, "B.Sc. in Software Engineering", "4 years", "BRAC University", 2026, "CGPA 3.65/4.00" }
                });

            migrationBuilder.InsertData(
                table: "CandidateLinks",
                columns: new[] { "Id", "CandidateProfileId", "Name", "Url" },
                values: new object[,]
                {
                    { 1, 1, "GitHub", "https://github.com/tanvir-ahmed-bd" },
                    { 2, 2, "GitHub", "https://github.com/nusrat-jahan-dev" },
                    { 3, 3, "GitHub", "https://github.com/farhan-kabir-cs" }
                });

            migrationBuilder.InsertData(
                table: "CandidateProjects",
                columns: new[] { "Id", "CandidateProfileId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Built a RESTful ASP.NET Core Web API with SQL Server for tracking parcel dispatch and rider status across Dhaka zones.", "Pathao-Style Delivery Tracker API" },
                    { 2, 1, "Developed an SME billing and VAT invoicing dashboard using ASP.NET Core MVC and Entity Framework Core.", "Sheba Ledger" },
                    { 3, 2, "Designed a responsive donor search and emergency request portal connecting verified donors in Chattogram.", "Chattogram Blood Bank Portal" },
                    { 4, 2, "Created a daily grocery price comparison web app for local markets with chart visualizations.", "BazarTrack" },
                    { 5, 3, "Built an ASP.NET Core MVC app allowing university students to view real-time shuttle schedules and reserve seats.", "Campus Bus Seat & Route Manager" }
                });

            migrationBuilder.InsertData(
                table: "CandidateSkills",
                columns: new[] { "CandidateProfileId", "SkillId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 1, 4 },
                    { 2, 2 },
                    { 2, 5 },
                    { 2, 6 },
                    { 3, 1 },
                    { 3, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CandidateLinks_CandidateProfileId",
                table: "CandidateLinks",
                column: "CandidateProfileId");

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateActivities_CandidateProfiles_CandidateProfileId",
                table: "CandidateActivities",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateCertifications_CandidateProfiles_CandidateProfileId",
                table: "CandidateCertifications",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateEducations_CandidateProfiles_CandidateProfileId",
                table: "CandidateEducations",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateProjects_CandidateProfiles_CandidateProfileId",
                table: "CandidateProjects",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateSkills_CandidateProfiles_CandidateProfileId",
                table: "CandidateSkills",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CandidateActivities_CandidateProfiles_CandidateProfileId",
                table: "CandidateActivities");

            migrationBuilder.DropForeignKey(
                name: "FK_CandidateCertifications_CandidateProfiles_CandidateProfileId",
                table: "CandidateCertifications");

            migrationBuilder.DropForeignKey(
                name: "FK_CandidateEducations_CandidateProfiles_CandidateProfileId",
                table: "CandidateEducations");

            migrationBuilder.DropForeignKey(
                name: "FK_CandidateProjects_CandidateProfiles_CandidateProfileId",
                table: "CandidateProjects");

            migrationBuilder.DropForeignKey(
                name: "FK_CandidateSkills_CandidateProfiles_CandidateProfileId",
                table: "CandidateSkills");

            migrationBuilder.DropTable(
                name: "CandidateLinks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateSkills",
                table: "CandidateSkills");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateProjects",
                table: "CandidateProjects");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateEducations",
                table: "CandidateEducations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateCertifications",
                table: "CandidateCertifications");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CandidateActivities",
                table: "CandidateActivities");

            migrationBuilder.DeleteData(
                table: "CandidateActivities",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CandidateActivities",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CandidateActivities",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CandidateCertifications",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CandidateCertifications",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CandidateEducations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CandidateEducations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CandidateEducations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CandidateProjects",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CandidateProjects",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CandidateProjects",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CandidateProjects",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CandidateProjects",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 2, 6 });

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "CandidateSkills",
                keyColumns: new[] { "CandidateProfileId", "SkillId" },
                keyValues: new object[] { 3, 3 });

            migrationBuilder.DeleteData(
                table: "CandidateProfiles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CandidateProfiles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CandidateProfiles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "seed-candidate-1");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "seed-candidate-2");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "seed-candidate-3");

            migrationBuilder.DropColumn(
                name: "LinkedInUrl",
                table: "CandidateProfiles");

            migrationBuilder.DropColumn(
                name: "PortfolioUrl",
                table: "CandidateProfiles");

            migrationBuilder.RenameTable(
                name: "CandidateSkills",
                newName: "CandidateSkill");

            migrationBuilder.RenameTable(
                name: "CandidateProjects",
                newName: "CandidateProject");

            migrationBuilder.RenameTable(
                name: "CandidateEducations",
                newName: "CandidateEducation");

            migrationBuilder.RenameTable(
                name: "CandidateCertifications",
                newName: "CandidateCertification");

            migrationBuilder.RenameTable(
                name: "CandidateActivities",
                newName: "CandidateActivity");

            migrationBuilder.RenameIndex(
                name: "IX_CandidateProjects_CandidateProfileId",
                table: "CandidateProject",
                newName: "IX_CandidateProject_CandidateProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_CandidateEducations_CandidateProfileId",
                table: "CandidateEducation",
                newName: "IX_CandidateEducation_CandidateProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_CandidateCertifications_CandidateProfileId",
                table: "CandidateCertification",
                newName: "IX_CandidateCertification_CandidateProfileId");

            migrationBuilder.RenameIndex(
                name: "IX_CandidateActivities_CandidateProfileId",
                table: "CandidateActivity",
                newName: "IX_CandidateActivity_CandidateProfileId");

            migrationBuilder.AlterColumn<string>(
                name: "ProfilePhotoPath",
                table: "CandidateProfiles",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "CandidateProfiles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "Address",
                table: "CandidateProfiles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationStatement",
                table: "CandidateProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ResumeFileName",
                table: "CandidateProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ResumeFilePath",
                table: "CandidateProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "CandidateProject",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "CandidateProject",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(1000)",
                oldMaxLength: 1000);

            migrationBuilder.AlterColumn<string>(
                name: "Result",
                table: "CandidateEducation",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Institution",
                table: "CandidateEducation",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Duration",
                table: "CandidateEducation",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "DegreeName",
                table: "CandidateEducation",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "VerificationLink",
                table: "CandidateCertification",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(250)",
                oldMaxLength: 250,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "CandidateCertification",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "CandidateCertification",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "CandidateActivity",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2500)",
                oldMaxLength: 2500);

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateSkill",
                table: "CandidateSkill",
                columns: new[] { "CandidateProfileId", "SkillId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateProject",
                table: "CandidateProject",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateEducation",
                table: "CandidateEducation",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateCertification",
                table: "CandidateCertification",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CandidateActivity",
                table: "CandidateActivity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateActivity_CandidateProfiles_CandidateProfileId",
                table: "CandidateActivity",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateCertification_CandidateProfiles_CandidateProfileId",
                table: "CandidateCertification",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateEducation_CandidateProfiles_CandidateProfileId",
                table: "CandidateEducation",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateProject_CandidateProfiles_CandidateProfileId",
                table: "CandidateProject",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CandidateSkill_CandidateProfiles_CandidateProfileId",
                table: "CandidateSkill",
                column: "CandidateProfileId",
                principalTable: "CandidateProfiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
