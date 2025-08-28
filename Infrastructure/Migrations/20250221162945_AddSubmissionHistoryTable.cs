using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSubmissionHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "Problem",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SubmissionHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProblemId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubmissionCode = table.Column<string>(type: "text", nullable: true),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubmissionHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SubmissionHistory_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SubmissionHistory_Problem_ProblemId",
                        column: x => x.ProblemId,
                        principalTable: "Problem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "3de6fb89-2f36-44d2-b019-ae0e7dbf979a", "AQAAAAIAAYagAAAAEIWDcaPInOEBQhBAElM3N9qNfNJiKnJYG1frmBpx8YinsI3bRYREB/GWTMmwczWk4A==" });

            migrationBuilder.CreateIndex(
                name: "IX_SubmissionHistory_ProblemId",
                table: "SubmissionHistory",
                column: "ProblemId");

            migrationBuilder.CreateIndex(
                name: "IX_SubmissionHistory_UserId",
                table: "SubmissionHistory",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubmissionHistory");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Problem");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "05ad4144-7f32-45e6-9811-aaec7ca7e85b", "AQAAAAIAAYagAAAAEGj2je5FxxGeVmBq8Ze4hWSLQ05TiC4OKaPwqcZUE99DRIcMnm/iYDOn7X5b/CKsMA==" });
        }
    }
}
