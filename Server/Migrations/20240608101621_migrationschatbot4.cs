using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappCloudApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class migrationschatbot4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoAnswers_ChatBots_ChatBotId",
                table: "AutoAnswers");

            migrationBuilder.AlterColumn<int>(
                name: "ChatBotId",
                table: "AutoAnswers",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_AutoAnswers_ChatBots_ChatBotId",
                table: "AutoAnswers",
                column: "ChatBotId",
                principalTable: "ChatBots",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AutoAnswers_ChatBots_ChatBotId",
                table: "AutoAnswers");

            migrationBuilder.AlterColumn<int>(
                name: "ChatBotId",
                table: "AutoAnswers",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AutoAnswers_ChatBots_ChatBotId",
                table: "AutoAnswers",
                column: "ChatBotId",
                principalTable: "ChatBots",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
