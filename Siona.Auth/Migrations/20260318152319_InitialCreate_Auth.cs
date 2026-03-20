using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Siona.Auth.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate_Auth : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AzureId = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(125)", maxLength: 125, nullable: false),
                    UserSurname = table.Column<string>(type: "nvarchar(125)", maxLength: 125, nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    UserJobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserDepartment = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    UserRole = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UserTour = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    UserCreationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    UserModificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UserTimestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "User_Sessions",
                columns: table => new
                {
                    SessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    SessionToken = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SessionStart = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SessionEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SessionIp = table.Column<string>(type: "nvarchar(45)", maxLength: 45, nullable: false),
                    SessionDeviceInfo = table.Column<string>(type: "nvarchar(225)", maxLength: 225, nullable: false),
                    SessionCreationDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    SessionTimestamp = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User_Sessions", x => x.SessionId);
                    table.ForeignKey(
                        name: "FK_User_Sessions_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_Sessions_UserId",
                table: "User_Sessions",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserEmail",
                table: "Users",
                column: "UserEmail",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "User_Sessions");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
