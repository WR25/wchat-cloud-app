using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappCloudApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class migrationschatbot3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "AutoAnswers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "AutoAnswers");
        }
    }
}
