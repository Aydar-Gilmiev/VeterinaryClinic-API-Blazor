using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinaryAPI.ContextDataBase;

namespace VeterinaryAPI.Migrations;

[DbContext(typeof(ContextDb))]
[Migration("20261023165000_UnicodeSearch")]
public class UnicodeSearch : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("CREATE COLLATION IF NOT EXISTS clinic_unicode (provider = icu, locale = 'und', deterministic = true);");

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("DROP COLLATION IF EXISTS clinic_unicode;");
}
