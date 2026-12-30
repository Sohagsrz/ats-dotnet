using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HireFlow.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCandidateProfileSummary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProfileSummary",
                table: "CandidateProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SummaryGeneratedAt",
                table: "CandidateProfiles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "CandidateProfiles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ProfileSummary", "SummaryGeneratedAt" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "CandidateProfiles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ProfileSummary", "SummaryGeneratedAt" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "CandidateProfiles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "ProfileSummary", "SummaryGeneratedAt" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfileSummary",
                table: "CandidateProfiles");

            migrationBuilder.DropColumn(
                name: "SummaryGeneratedAt",
                table: "CandidateProfiles");
        }
    }
}
