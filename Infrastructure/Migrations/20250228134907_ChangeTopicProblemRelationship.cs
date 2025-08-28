using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeTopicProblemRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TopicProblem");

            migrationBuilder.AddColumn<Guid>(
                name: "TopicId",
                table: "Problem",
                type: "uuid",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEB6jh4p9wqk0IGVCC09wuYlhvoIj3rFEp5Mt6b+X2rgBTq5Skajc8ikFI9Sbr7IBpQ==");

            migrationBuilder.CreateIndex(
                name: "IX_Problem_TopicId",
                table: "Problem",
                column: "TopicId");

            migrationBuilder.AddForeignKey(
                name: "FK_Problem_Topic_TopicId",
                table: "Problem",
                column: "TopicId",
                principalTable: "Topic",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Problem_Topic_TopicId",
                table: "Problem");

            migrationBuilder.DropIndex(
                name: "IX_Problem_TopicId",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "TopicId",
                table: "Problem");

            migrationBuilder.CreateTable(
                name: "TopicProblem",
                columns: table => new
                {
                    TopicId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProblemId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Id = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TopicProblem", x => new { x.TopicId, x.ProblemId });
                    table.ForeignKey(
                        name: "FK_TopicProblem_Problem_ProblemId",
                        column: x => x.ProblemId,
                        principalTable: "Problem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TopicProblem_Topic_TopicId",
                        column: x => x.TopicId,
                        principalTable: "Topic",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAELPqHLYRFYCilaAVs/3I33E9ErL8bG62+t9M7SiOef575EDkTzcIy9ruj3u2xMJ+Yw==");

            migrationBuilder.CreateIndex(
                name: "IX_TopicProblem_ProblemId",
                table: "TopicProblem",
                column: "ProblemId");
        }
    }
}
