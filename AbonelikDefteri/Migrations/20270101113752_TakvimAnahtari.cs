using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbonelikDefteri.Migrations
{
    /// <inheritdoc />
    public partial class TakvimAnahtari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TakvimAnahtariOzeti",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 64,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_TakvimAnahtariOzeti",
                table: "AspNetUsers",
                column: "TakvimAnahtariOzeti",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_TakvimAnahtariOzeti",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "TakvimAnahtariOzeti",
                table: "AspNetUsers");
        }
    }
}
