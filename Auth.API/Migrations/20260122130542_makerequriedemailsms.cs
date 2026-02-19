using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Auth.API.Migrations
{
    /// <inheritdoc />
    public partial class makerequriedemailsms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Authentication",
                keyColumn: "Id",
                keyValue: new Guid("0ddeaca4-2685-46e6-9233-1863e16b3abe"));

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "Id",
                keyValue: new Guid("238d255d-308e-4d18-8522-df92093e864d"));

            migrationBuilder.DeleteData(
                table: "UserPreferences",
                keyColumn: "Id",
                keyValue: new Guid("134823f9-b0d7-4393-8f29-e2ee37e939f7"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("fb9f3a61-b4fa-45d1-98e6-89e2be5ddf4d"));

            migrationBuilder.AlterColumn<bool>(
                name: "EmailNotification",
                table: "UserPreferences",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true,
                oldDefaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<bool>(
                name: "EmailNotification",
                table: "UserPreferences",
                type: "bit",
                nullable: true,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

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
        }
    }
}
