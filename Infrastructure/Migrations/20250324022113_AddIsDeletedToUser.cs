using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsDeletedToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "AspNetUsers",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                columns: new[] { "IsDeleted", "PasswordHash" },
                values: new object[] { false, "AQAAAAIAAYagAAAAEATq089X9adDR+hHt8G/rsvvqs3xushcD5JtK0BUkVk8Cc6378tOq6a5fcMptl5Y+w==" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGjBx+Q5Jk9SaVE7IarM5HiNQ+Xxr5x2xY8h1WeXnzSA3dgPMvXfEakoibKr6VmKpQ==");
        }
    }
}
