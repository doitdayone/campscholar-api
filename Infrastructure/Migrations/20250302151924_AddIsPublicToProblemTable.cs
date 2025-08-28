using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsPublicToProblemTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsPrivate",
                table: "TestCase",
                newName: "IsPublic");

            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Problem",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGQUXfnVt3xKON+5FNxA23CA6vN9IdECE9jC0obkVNO2/p0wrn56RtYkqM620FlHKA==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Problem");

            migrationBuilder.RenameColumn(
                name: "IsPublic",
                table: "TestCase",
                newName: "IsPrivate");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMOOArR+cVdB58v4GZgiYQBZNpIHQiaktASIMhnBQO/Cn7XksK6R6cn+UhQsFUqVKQ==");
        }
    }
}
