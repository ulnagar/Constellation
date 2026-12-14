using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Constellation.Infrastructure.Persistence.EnrolmentContext.Migrations
{
    /// <inheritdoc />
    public partial class UpdateMailingAddressConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Parents_EnrolmentUserId",
                table: "Parents",
                column: "EnrolmentUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Parents_AspNetUsers_EnrolmentUserId",
                table: "Parents",
                column: "EnrolmentUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Parents_AspNetUsers_EnrolmentUserId",
                table: "Parents");

            migrationBuilder.DropIndex(
                name: "IX_Parents_EnrolmentUserId",
                table: "Parents");
        }
    }
}
