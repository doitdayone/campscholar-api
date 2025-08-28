using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifyContestTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                table: "SubmissionHistory",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Score",
                table: "SubmissionHistory",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TotalMemoryUsageInMB",
                table: "SubmissionHistory",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                table: "Submission",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LandingPageFileName",
                table: "Contest",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ParticipantType",
                table: "Contest",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELPqHLYRFYCilaAVs/3I33E9ErL8bG62+t9M7SiOef575EDkTzcIy9ruj3u2xMJ+Yw==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Feedback",
                table: "SubmissionHistory");

            migrationBuilder.DropColumn(
                name: "Score",
                table: "SubmissionHistory");

            migrationBuilder.DropColumn(
                name: "TotalMemoryUsageInMB",
                table: "SubmissionHistory");

            migrationBuilder.DropColumn(
                name: "Feedback",
                table: "Submission");

            migrationBuilder.DropColumn(
                name: "LandingPageFileName",
                table: "Contest");

            migrationBuilder.DropColumn(
                name: "ParticipantType",
                table: "Contest");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEN+t3NwmjDKeCfqtPAY2Gj0OmeQKmUbCR7oFHnbuIGZSu0etci1g3IxZ82rf2dGVqQ==");
        }
    }
}
