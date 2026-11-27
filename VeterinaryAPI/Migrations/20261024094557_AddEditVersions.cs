using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinaryAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddEditVersions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Edit_Version",
                table: "Patients",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Edit_Version",
                table: "Appointments",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Edit_Version",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "Edit_Version",
                table: "Appointments");
        }
    }
}
