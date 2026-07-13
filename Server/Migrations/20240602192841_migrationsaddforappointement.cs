using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappCloudApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class migrationsaddforappointement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "For",
                table: "Appointments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "For",
                table: "Appointments");
        }
    }
}
