using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CY_Training.Migrations
{
    /// <inheritdoc />
    public partial class AddAdvancedFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CorrectFlag",
                table: "Missions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Hint",
                table: "Missions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TargetUrl",
                table: "Missions",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CorrectFlag",
                table: "Missions");

            migrationBuilder.DropColumn(
                name: "Hint",
                table: "Missions");

            migrationBuilder.DropColumn(
                name: "TargetUrl",
                table: "Missions");
        }
    }
}
