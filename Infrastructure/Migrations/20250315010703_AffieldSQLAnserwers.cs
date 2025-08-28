using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AffieldSQLAnserwers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SQLSolution",
                table: "Problem",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIVVi+tWPEHLAPDVnEd2HCMiLmf94KaxHN6dfJ0NC6z/iouR4MuvLG60qraJqkHuTQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SQLSolution",
                table: "Problem");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECIWVKkItSiDrqXvNEY8p0umAO4DKMogotZtjs2wEdCnJNBfpljrNOMDaMApD/VqYg==");
        }
    }
}
