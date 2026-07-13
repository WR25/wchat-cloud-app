using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappCloudApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class migrationAdressIP3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastTimeConnect",
                table: "AdressIPUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "NameBrowser",
                table: "AdressIPUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameCity",
                table: "AdressIPUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameCountry",
                table: "AdressIPUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameDevice",
                table: "AdressIPUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameOS",
                table: "AdressIPUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NameRegion",
                table: "AdressIPUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LastTimeConnect",
                table: "AdressIPUsers");

            migrationBuilder.DropColumn(
                name: "NameBrowser",
                table: "AdressIPUsers");

            migrationBuilder.DropColumn(
                name: "NameCity",
                table: "AdressIPUsers");

            migrationBuilder.DropColumn(
                name: "NameCountry",
                table: "AdressIPUsers");

            migrationBuilder.DropColumn(
                name: "NameDevice",
                table: "AdressIPUsers");

            migrationBuilder.DropColumn(
                name: "NameOS",
                table: "AdressIPUsers");

            migrationBuilder.DropColumn(
                name: "NameRegion",
                table: "AdressIPUsers");
        }
    }
}
