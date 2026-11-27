using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinaryAPI.Migrations;

public partial class UseModelAttributes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Снимок EF теперь использует атрибуты моделей.
        // Ограничения CHECK уже созданы InitialCreate и остаются в PostgreSQL.
        // Схему и данные при этом переходе менять не требуется.
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Эта миграция не меняет схему базы данных.
    }
}
