using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifySubmissionHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Runtime",
                table: "SubmissionHistory",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "TotalPassedTestCases",
                table: "SubmissionHistory",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TotalTestCases",
                table: "SubmissionHistory",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEN+t3NwmjDKeCfqtPAY2Gj0OmeQKmUbCR7oFHnbuIGZSu0etci1g3IxZ82rf2dGVqQ==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Runtime",
                table: "SubmissionHistory");

            migrationBuilder.DropColumn(
                name: "TotalPassedTestCases",
                table: "SubmissionHistory");

            migrationBuilder.DropColumn(
                name: "TotalTestCases",
                table: "SubmissionHistory");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIWDcaPInOEBQhBAElM3N9qNfNJiKnJYG1frmBpx8YinsI3bRYREB/GWTMmwczWk4A==");
        }
    }
}
