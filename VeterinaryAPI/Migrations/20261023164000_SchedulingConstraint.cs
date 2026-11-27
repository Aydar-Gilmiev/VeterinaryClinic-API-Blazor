using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using VeterinaryAPI.ContextDataBase;

namespace VeterinaryAPI.Migrations;

[DbContext(typeof(ContextDb))]
[Migration("20261023164000_SchedulingConstraint")]
public class SchedulingConstraint : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS btree_gist;");
        // Полуоткрытые интервалы допускают соседние записи, например 10:00–10:30 и 10:30–11:00.
        migrationBuilder.Sql("""
            ALTER TABLE "Appointments" ADD CONSTRAINT "EX_Appointments_DoctorTime"
            EXCLUDE USING gist (
                "Doctor_Id_Fk" WITH =,
                tsrange("Start_Date", "End_Date", '[)') WITH &&
            ) WHERE ("Status" <> 'Отменён');
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("ALTER TABLE \"Appointments\" DROP CONSTRAINT \"EX_Appointments_DoctorTime\";");
    }
}
