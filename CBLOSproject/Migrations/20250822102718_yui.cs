using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CBLOSproject.Migrations
{
    /// <inheritdoc />
    public partial class yui : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LoanApplications_UserProfiles_UserProfileUserId",
                table: "LoanApplications");

            migrationBuilder.DropIndex(
                name: "IX_LoanApplications_UserProfileUserId",
                table: "LoanApplications");

            migrationBuilder.DropColumn(
                name: "UserProfileUserId",
                table: "LoanApplications");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserProfileUserId",
                table: "LoanApplications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_LoanApplications_UserProfileUserId",
                table: "LoanApplications",
                column: "UserProfileUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_LoanApplications_UserProfiles_UserProfileUserId",
                table: "LoanApplications",
                column: "UserProfileUserId",
                principalTable: "UserProfiles",
                principalColumn: "UserId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
