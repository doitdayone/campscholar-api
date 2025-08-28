using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ModifyCollaborationTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Collaboration_AspNetUsers_User",
                table: "Collaboration");

            migrationBuilder.DropIndex(
                name: "IX_Collaboration_User",
                table: "Collaboration");

            migrationBuilder.DropColumn(
                name: "User",
                table: "Collaboration");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMFIIMItxaeeReuWQt9gepUDDreGjYN6nOXH5tJq5tcy1BcpdzReZmauXVIhsOpncg==");

            migrationBuilder.CreateIndex(
                name: "IX_Collaboration_CollaboratorId",
                table: "Collaboration",
                column: "CollaboratorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Collaboration_AspNetUsers_CollaboratorId",
                table: "Collaboration",
                column: "CollaboratorId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Collaboration_AspNetUsers_CollaboratorId",
                table: "Collaboration");

            migrationBuilder.DropIndex(
                name: "IX_Collaboration_CollaboratorId",
                table: "Collaboration");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEB6jh4p9wqk0IGVCC09wuYlhvoIj3rFEp5Mt6b+X2rgBTq5Skajc8ikFI9Sbr7IBpQ==");

            migrationBuilder.AddColumn<Guid>(
                name: "User",
                table: "Collaboration",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Collaboration_User",
                table: "Collaboration",
                column: "User");

            migrationBuilder.AddForeignKey(
                name: "FK_Collaboration_AspNetUsers_User",
                table: "Collaboration",
                column: "User",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
