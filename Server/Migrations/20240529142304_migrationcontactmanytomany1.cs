using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WhatsappCloudApp.Server.Migrations
{
    /// <inheritdoc />
    public partial class migrationcontactmanytomany1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactTeam_Contacts_ContactsId",
                table: "ContactTeam");

            migrationBuilder.DropForeignKey(
                name: "FK_ContactTeam_Teams_TeamsId",
                table: "ContactTeam");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ContactTeam",
                table: "ContactTeam");

            migrationBuilder.RenameTable(
                name: "ContactTeam",
                newName: "TeamContacts");

            migrationBuilder.RenameIndex(
                name: "IX_ContactTeam_TeamsId",
                table: "TeamContacts",
                newName: "IX_TeamContacts_TeamsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_TeamContacts",
                table: "TeamContacts",
                columns: new[] { "ContactsId", "TeamsId" });

            migrationBuilder.AddForeignKey(
                name: "FK_TeamContacts_Contacts_ContactsId",
                table: "TeamContacts",
                column: "ContactsId",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TeamContacts_Teams_TeamsId",
                table: "TeamContacts",
                column: "TeamsId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TeamContacts_Contacts_ContactsId",
                table: "TeamContacts");

            migrationBuilder.DropForeignKey(
                name: "FK_TeamContacts_Teams_TeamsId",
                table: "TeamContacts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_TeamContacts",
                table: "TeamContacts");

            migrationBuilder.RenameTable(
                name: "TeamContacts",
                newName: "ContactTeam");

            migrationBuilder.RenameIndex(
                name: "IX_TeamContacts_TeamsId",
                table: "ContactTeam",
                newName: "IX_ContactTeam_TeamsId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ContactTeam",
                table: "ContactTeam",
                columns: new[] { "ContactsId", "TeamsId" });

            migrationBuilder.AddForeignKey(
                name: "FK_ContactTeam_Contacts_ContactsId",
                table: "ContactTeam",
                column: "ContactsId",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactTeam_Teams_TeamsId",
                table: "ContactTeam",
                column: "TeamsId",
                principalTable: "Teams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
