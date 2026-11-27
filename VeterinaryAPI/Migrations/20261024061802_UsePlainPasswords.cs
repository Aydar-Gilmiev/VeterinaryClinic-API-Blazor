using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinaryAPI.Migrations
{
    /// <inheritdoc />
    public partial class UsePlainPasswords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Password_Hash",
                table: "Users",
                newName: "Password");

            // Старые пароли были хешами, поэтому восстановить исходные строки невозможно.
            // Пароли ранее созданных сотрудников назначаются отдельно после обновления базы.
            migrationBuilder.Sql("UPDATE \"Users\" SET \"Password\" = '';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Password",
                table: "Users",
                newName: "Password_Hash");
        }
    }
}
