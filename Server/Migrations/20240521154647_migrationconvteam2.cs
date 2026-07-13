using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappCloudApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class migrationconvteam2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConvTeamUser_ConvTeam_ConvTeamsId",
                table: "ConvTeamUser");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_ConvTeam_ConvTeamId",
                table: "Messages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConvTeam",
                table: "ConvTeam");

            migrationBuilder.RenameTable(
                name: "ConvTeam",
                newName: "ConvTeams");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConvTeams",
                table: "ConvTeams",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConvTeamUser_ConvTeams_ConvTeamsId",
                table: "ConvTeamUser",
                column: "ConvTeamsId",
                principalTable: "ConvTeams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_ConvTeams_ConvTeamId",
                table: "Messages",
                column: "ConvTeamId",
                principalTable: "ConvTeams",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ConvTeamUser_ConvTeams_ConvTeamsId",
                table: "ConvTeamUser");

            migrationBuilder.DropForeignKey(
                name: "FK_Messages_ConvTeams_ConvTeamId",
                table: "Messages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ConvTeams",
                table: "ConvTeams");

            migrationBuilder.RenameTable(
                name: "ConvTeams",
                newName: "ConvTeam");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ConvTeam",
                table: "ConvTeam",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ConvTeamUser_ConvTeam_ConvTeamsId",
                table: "ConvTeamUser",
                column: "ConvTeamsId",
                principalTable: "ConvTeam",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Messages_ConvTeam_ConvTeamId",
                table: "Messages",
                column: "ConvTeamId",
                principalTable: "ConvTeam",
                principalColumn: "Id");
        }
    }
}
