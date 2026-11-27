using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VeterinaryAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClinicServices",
                columns: table => new
                {
                    Service_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Service_Name = table.Column<string>(type: "text", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    Is_Active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicServices", x => x.Service_Id);
                    table.CheckConstraint("CK_Service_Price", "\"Price\" >= 0");
                });

            migrationBuilder.CreateTable(
                name: "Owners",
                columns: table => new
                {
                    Owner_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Owner_Name = table.Column<string>(type: "text", nullable: false),
                    Phone = table.Column<string>(type: "text", nullable: false),
                    Email = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Owners", x => x.Owner_Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Patient_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Patient_Name = table.Column<string>(type: "text", nullable: false),
                    Species = table.Column<string>(type: "text", nullable: false),
                    Breed = table.Column<string>(type: "text", nullable: false),
                    Sex = table.Column<string>(type: "text", nullable: false),
                    Birth_Date = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Patient_Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Role_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Role_Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Role_Id);
                });

            migrationBuilder.CreateTable(
                name: "PatientOwners",
                columns: table => new
                {
                    PatientOwner_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Patient_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Owner_Id_Fk = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientOwners", x => x.PatientOwner_Id);
                    table.ForeignKey(
                        name: "FK_PatientOwners_Owners_Owner_Id_Fk",
                        column: x => x.Owner_Id_Fk,
                        principalTable: "Owners",
                        principalColumn: "Owner_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PatientOwners_Patients_Patient_Id_Fk",
                        column: x => x.Patient_Id_Fk,
                        principalTable: "Patients",
                        principalColumn: "Patient_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    User_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    User_Name = table.Column<string>(type: "text", nullable: false),
                    Login = table.Column<string>(type: "text", nullable: false),
                    Password_Hash = table.Column<string>(type: "text", nullable: false),
                    Role_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Is_Active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.User_Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_Role_Id_Fk",
                        column: x => x.Role_Id_Fk,
                        principalTable: "Roles",
                        principalColumn: "Role_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Appointment_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Patient_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Doctor_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Start_Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    End_Date = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Appointment_Id);
                    table.CheckConstraint("CK_Appointment_Interval", "\"End_Date\" > \"Start_Date\"");
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_Patient_Id_Fk",
                        column: x => x.Patient_Id_Fk,
                        principalTable: "Patients",
                        principalColumn: "Patient_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Users_Doctor_Id_Fk",
                        column: x => x.Doctor_Id_Fk,
                        principalTable: "Users",
                        principalColumn: "User_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserSessions",
                columns: table => new
                {
                    UserSession_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    User_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Token_Hash = table.Column<string>(type: "text", nullable: false),
                    Expires_At = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSessions", x => x.UserSession_Id);
                    table.ForeignKey(
                        name: "FK_UserSessions_Users_User_Id_Fk",
                        column: x => x.User_Id_Fk,
                        principalTable: "Users",
                        principalColumn: "User_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    Invoice_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Appointment_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    Created_At = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Invoice_Id);
                    table.ForeignKey(
                        name: "FK_Invoices_Appointments_Appointment_Id_Fk",
                        column: x => x.Appointment_Id_Fk,
                        principalTable: "Appointments",
                        principalColumn: "Appointment_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecords",
                columns: table => new
                {
                    MedicalRecord_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Appointment_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Complaints = table.Column<string>(type: "text", nullable: false),
                    Examination = table.Column<string>(type: "text", nullable: false),
                    Diagnosis = table.Column<string>(type: "text", nullable: false),
                    Prescriptions = table.Column<string>(type: "text", nullable: false),
                    Recommendations = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecords", x => x.MedicalRecord_Id);
                    table.ForeignKey(
                        name: "FK_MedicalRecords_Appointments_Appointment_Id_Fk",
                        column: x => x.Appointment_Id_Fk,
                        principalTable: "Appointments",
                        principalColumn: "Appointment_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Vaccinations",
                columns: table => new
                {
                    Vaccination_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Appointment_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Vaccine_Name = table.Column<string>(type: "text", nullable: false),
                    Batch_Number = table.Column<string>(type: "text", nullable: false),
                    Vaccination_Date = table.Column<DateOnly>(type: "date", nullable: false),
                    Next_Date = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vaccinations", x => x.Vaccination_Id);
                    table.CheckConstraint("CK_Vaccination_Dates", "\"Next_Date\" IS NULL OR \"Next_Date\" >= \"Vaccination_Date\"");
                    table.ForeignKey(
                        name: "FK_Vaccinations_Appointments_Appointment_Id_Fk",
                        column: x => x.Appointment_Id_Fk,
                        principalTable: "Appointments",
                        principalColumn: "Appointment_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VisitServices",
                columns: table => new
                {
                    VisitService_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Appointment_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Service_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Service_Name = table.Column<string>(type: "text", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisitServices", x => x.VisitService_Id);
                    table.CheckConstraint("CK_VisitService_Price", "\"Price\" >= 0 AND \"Quantity\" > 0");
                    table.ForeignKey(
                        name: "FK_VisitServices_Appointments_Appointment_Id_Fk",
                        column: x => x.Appointment_Id_Fk,
                        principalTable: "Appointments",
                        principalColumn: "Appointment_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VisitServices_ClinicServices_Service_Id_Fk",
                        column: x => x.Service_Id_Fk,
                        principalTable: "ClinicServices",
                        principalColumn: "Service_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Payment_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Invoice_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    User_Id_Fk = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    Paid_At = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Payment_Method = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Payment_Id);
                    table.ForeignKey(
                        name: "FK_Payments_Invoices_Invoice_Id_Fk",
                        column: x => x.Invoice_Id_Fk,
                        principalTable: "Invoices",
                        principalColumn: "Invoice_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_User_Id_Fk",
                        column: x => x.User_Id_Fk,
                        principalTable: "Users",
                        principalColumn: "User_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Doctor_Id_Fk",
                table: "Appointments",
                column: "Doctor_Id_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_Patient_Id_Fk",
                table: "Appointments",
                column: "Patient_Id_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_Appointment_Id_Fk",
                table: "Invoices",
                column: "Appointment_Id_Fk",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_Appointment_Id_Fk",
                table: "MedicalRecords",
                column: "Appointment_Id_Fk",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientOwners_Owner_Id_Fk",
                table: "PatientOwners",
                column: "Owner_Id_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_PatientOwners_Patient_Id_Fk_Owner_Id_Fk",
                table: "PatientOwners",
                columns: new[] { "Patient_Id_Fk", "Owner_Id_Fk" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_Invoice_Id_Fk",
                table: "Payments",
                column: "Invoice_Id_Fk",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_User_Id_Fk",
                table: "Payments",
                column: "User_Id_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Role_Name",
                table: "Roles",
                column: "Role_Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Login",
                table: "Users",
                column: "Login",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Role_Id_Fk",
                table: "Users",
                column: "Role_Id_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_UserSessions_Token_Hash",
                table: "UserSessions",
                column: "Token_Hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserSessions_User_Id_Fk",
                table: "UserSessions",
                column: "User_Id_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_Vaccinations_Appointment_Id_Fk",
                table: "Vaccinations",
                column: "Appointment_Id_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_VisitServices_Appointment_Id_Fk",
                table: "VisitServices",
                column: "Appointment_Id_Fk");

            migrationBuilder.CreateIndex(
                name: "IX_VisitServices_Service_Id_Fk",
                table: "VisitServices",
                column: "Service_Id_Fk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedicalRecords");

            migrationBuilder.DropTable(
                name: "PatientOwners");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "UserSessions");

            migrationBuilder.DropTable(
                name: "Vaccinations");

            migrationBuilder.DropTable(
                name: "VisitServices");

            migrationBuilder.DropTable(
                name: "Owners");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "ClinicServices");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
