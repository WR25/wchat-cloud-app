using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappCloudApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class migrationconvteam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ConvTeamId",
                table: "Messages",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ConvTeam",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvTeam", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConvTeamUser",
                columns: table => new
                {
                    ConvTeamsId = table.Column<int>(type: "int", nullable: false),
                    UsersId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvTeamUser", x => new { x.ConvTeamsId, x.UsersId });
                    table.ForeignKey(
                        name: "FK_ConvTeamUser_ConvTeam_ConvTeamsId",
                        column: x => x.ConvTeamsId,
                        principalTable: "ConvTeam",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ConvTeamUser_Users_UsersId",
                        column: x => x.UsersId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConvTeamId",
                table: "Messages",
                column: "ConvTeamId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvTeamUser_UsersId",
                table: "ConvTeamUser",
                column: "UsersId");

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_ConvTeam_ConvTeamId",
                table: "Messages",
                column: "ConvTeamId",
                principalTable: "ConvTeam",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Messages_ConvTeam_ConvTeamId",
                table: "Messages");

            migrationBuilder.DropTable(
                name: "ConvTeamUser");

            migrationBuilder.DropTable(
                name: "ConvTeam");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ConvTeamId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "ConvTeamId",
                table: "Messages");
        }
    }
}
