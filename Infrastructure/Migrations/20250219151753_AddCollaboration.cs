using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCollaboration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Collaboration",
                columns: table => new
                {
                    ContestId = table.Column<Guid>(type: "uuid", nullable: false),
                    CollaboratorId = table.Column<Guid>(type: "uuid", nullable: false),
                    User = table.Column<Guid>(type: "uuid", nullable: true),
                    Id = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", maxLength: 36, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Collaboration", x => new { x.ContestId, x.CollaboratorId });
                    table.ForeignKey(
                        name: "FK_Collaboration_AspNetUsers_User",
                        column: x => x.User,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Collaboration_Contest_ContestId",
                        column: x => x.ContestId,
                        principalTable: "Contest",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "3de6fb89-2f36-44d2-b019-ae0e7dbf979a", "AQAAAAIAAYagAAAAEHLGr6d29qhnHbD038PG/pAcyyCFNvn8LHvdRCddwPHUEXD9RmG155lz+DAFiajBaw==" });

            migrationBuilder.CreateIndex(
                name: "IX_Collaboration_User",
                table: "Collaboration",
                column: "User");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Collaboration");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: new Guid("dc5d74f1-4ea0-4a24-9b30-90a6fb4920cf"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash" },
                values: new object[] { "954267a2-dd02-446b-bae7-936a50794605", "AQAAAAIAAYagAAAAEOBf3xjPo+nbfdBJCHjPHLZKOLi53XfCjzmzWXUdhd05tQjycEf3jZ9sfLmN1Bb6WQ==" });
        }
    }
}
