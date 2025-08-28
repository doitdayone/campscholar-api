using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTestCaseSQLCommandColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TestCaseSQLCommand",
                table: "Problem");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGjBx+Q5Jk9SaVE7IarM5HiNQ+Xxr5x2xY8h1WeXnzSA3dgPMvXfEakoibKr6VmKpQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TestCaseSQLCommand",
                table: "Problem",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPZbmdMS/pWSa8XHnLcbwWLEAsOoFQQrW+TfTo607nTHo+1Z2mTUZN+SCnNYh9kXlA==");
        }
    }
}
