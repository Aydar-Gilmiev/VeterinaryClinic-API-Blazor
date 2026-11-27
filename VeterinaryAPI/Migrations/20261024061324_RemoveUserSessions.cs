using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace VeterinaryAPI.Migrations
{
    /// <inheritdoc />
    public partial class RemoveUserSessions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserSessions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserSessions",
                columns: table => new
                {
                    UserSession_Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Expires_At = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Token_Hash = table.Column<string>(type: "text", nullable: false),
                    User_Id_Fk = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_UserSessions_Token_Hash",
                table: "UserSessions",
                column: "Token_Hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserSessions_User_Id_Fk",
                table: "UserSessions",
                column: "User_Id_Fk");
        }
    }
}
