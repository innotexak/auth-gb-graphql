using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Auth.API.Migrations
{
    /// <inheritdoc />
    public partial class changepreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Authentication",
                keyColumn: "Id",
                keyValue: new Guid("ad2b0a41-ca0f-445a-b36e-0dcc1f122b78"));

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: new Guid("b83957bf-91eb-49bf-9fec-a787dba86157"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("76953481-9f77-4a6a-b867-da9e1f93a486"));

            migrationBuilder.DropColumn(
                name: "Preferences_EmailNotification",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Preferences_ProfileVisibility",
                table: "Users");

            migrationBuilder.AlterColumn<string>(
                name: "Bio",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Avatar",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "UserPreferences",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileVisibility = table.Column<int>(type: "int", nullable: false),
                    EmailNotification = table.Column<bool>(type: "bit", nullable: true, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPreferences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPreferences_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Avatar", "Bio", "Email", "FirstName", "LastName", "Password", "Username" },
                values: new object[] { new Guid("fb9f3a61-b4fa-45d1-98e6-89e2be5ddf4d"), "default-avatar.png", "Software Developer", "user@gmail.com", "", "", "password123", "user123" });

            migrationBuilder.InsertData(
                table: "Authentication",
                columns: new[] { "Id", "RefreshToken", "RefreshTokenExpiryTime", "Role", "UserId" },
                values: new object[] { new Guid("0ddeaca4-2685-46e6-9233-1863e16b3abe"), "refreshToken", new DateTime(2026, 1, 28, 9, 17, 25, 546, DateTimeKind.Utc).AddTicks(8368), "User", new Guid("fb9f3a61-b4fa-45d1-98e6-89e2be5ddf4d") });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Content", "Description", "Title", "UserId" },
                values: new object[] { new Guid("238d255d-308e-4d18-8522-df92093e864d"), "This is the content", "First Post", "Hello World", new Guid("fb9f3a61-b4fa-45d1-98e6-89e2be5ddf4d") });

            migrationBuilder.InsertData(
                table: "UserPreferences",
                columns: new[] { "Id", "EmailNotification", "ProfileVisibility", "UserId" },
                values: new object[] { new Guid("134823f9-b0d7-4393-8f29-e2ee37e939f7"), true, 2, new Guid("fb9f3a61-b4fa-45d1-98e6-89e2be5ddf4d") });

            migrationBuilder.CreateIndex(
                name: "IX_UserPreferences_UserId",
                table: "UserPreferences",
                column: "UserId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserPreferences");

            migrationBuilder.DeleteData(
                table: "Authentication",
                keyColumn: "Id",
                keyValue: new Guid("0ddeaca4-2685-46e6-9233-1863e16b3abe"));

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: new Guid("238d255d-308e-4d18-8522-df92093e864d"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("fb9f3a61-b4fa-45d1-98e6-89e2be5ddf4d"));

            migrationBuilder.AlterColumn<string>(
                name: "Bio",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Avatar",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Preferences_EmailNotification",
                table: "Users",
                type: "bit",
                maxLength: 10,
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "Preferences_ProfileVisibility",
                table: "Users",
                type: "int",
                maxLength: 10,
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Avatar", "Bio", "Email", "FirstName", "LastName", "Password", "Username" },
                values: new object[] { new Guid("76953481-9f77-4a6a-b867-da9e1f93a486"), "default-avatar.png", "Software Developer", "user@gmail.com", "", "", "password123", "user123" });

            migrationBuilder.InsertData(
                table: "Authentication",
                columns: new[] { "Id", "RefreshToken", "RefreshTokenExpiryTime", "Role", "UserId" },
                values: new object[] { new Guid("ad2b0a41-ca0f-445a-b36e-0dcc1f122b78"), "refreshToken", new DateTime(2026, 1, 7, 13, 55, 17, 409, DateTimeKind.Utc).AddTicks(3038), "User", new Guid("76953481-9f77-4a6a-b867-da9e1f93a486") });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Content", "Description", "Title", "UserId" },
                values: new object[] { new Guid("b83957bf-91eb-49bf-9fec-a787dba86157"), "This is the content", "First Post", "Hello World", new Guid("76953481-9f77-4a6a-b867-da9e1f93a486") });
        }
    }
}
