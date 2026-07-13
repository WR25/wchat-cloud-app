using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappCloudApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class migrationschatbot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChatBots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    idTeam = table.Column<int>(type: "int", nullable: false),
                    IdWhatsapp = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatBots", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AutoAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Key = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChatBotId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutoAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AutoAnswers_ChatBots_ChatBotId",
                        column: x => x.ChatBotId,
                        principalTable: "ChatBots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AutoAnswers_ChatBotId",
                table: "AutoAnswers",
                column: "ChatBotId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AutoAnswers");

            migrationBuilder.DropTable(
                name: "ChatBots");
        }
    }
}
