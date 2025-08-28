using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddTwoTypesOfProblem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Problem_Contest_ContestId",
                table: "Problem");

            migrationBuilder.DropForeignKey(
                name: "FK_Problem_Topic_TopicId",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "Feedback",
                table: "Grading");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Problem",
                type: "character varying(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ParentId",
                table: "Problem",
                type: "uuid",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAECknbr17xYH3DUL8Xa+W9O1MVmYUEfV1ifqR9f2FOmGqqVPzFkkAJDRHMGJbwcCHEA==");

            migrationBuilder.CreateIndex(
                name: "IX_Problem_ParentId",
                table: "Problem",
                column: "ParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Problem_Contest_ContestId",
                table: "Problem",
                column: "ContestId",
                principalTable: "Contest",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Problem_Problem_ParentId",
                table: "Problem",
                column: "ParentId",
                principalTable: "Problem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Problem_Topic_TopicId",
                table: "Problem",
                column: "TopicId",
                principalTable: "Topic",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AlterColumn<double>(
                name: "Point",
                table: "Problem",
                type: "double precision",
                nullable: true,
                oldClrType: typeof(double),
                oldType: "double precision");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Problem_Contest_ContestId",
                table: "Problem");

            migrationBuilder.DropForeignKey(
                name: "FK_Problem_Problem_ParentId",
                table: "Problem");

            migrationBuilder.DropForeignKey(
                name: "FK_Problem_Topic_TopicId",
                table: "Problem");

            migrationBuilder.DropIndex(
                name: "IX_Problem_ParentId",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Problem");

            migrationBuilder.DropColumn(
                name: "ParentId",
                table: "Problem");

            migrationBuilder.AddColumn<string>(
                name: "Feedback",
                table: "Grading",
                type: "text",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGQUXfnVt3xKON+5FNxA23CA6vN9IdECE9jC0obkVNO2/p0wrn56RtYkqM620FlHKA==");

            migrationBuilder.AddForeignKey(
                name: "FK_Problem_Contest_ContestId",
                table: "Problem",
                column: "ContestId",
                principalTable: "Contest",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Problem_Topic_TopicId",
                table: "Problem",
                column: "TopicId",
                principalTable: "Topic",
                principalColumn: "Id");

            migrationBuilder.AlterColumn<double>(
                name: "Point",
                table: "Problem",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0,
                oldClrType: typeof(double),
                oldType: "double precision",
                oldNullable: true);
        }
    }
}
