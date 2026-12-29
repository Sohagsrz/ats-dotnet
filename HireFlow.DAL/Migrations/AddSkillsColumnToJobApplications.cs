using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HireFlow.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddSkillsColumnToJobApplications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Skills",
                table: "JobApplications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Skills",
                table: "JobApplications");
        }
    }
}
