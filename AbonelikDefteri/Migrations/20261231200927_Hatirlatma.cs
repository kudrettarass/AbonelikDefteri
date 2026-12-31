using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AbonelikDefteri.Migrations
{
    /// <inheritdoc />
    public partial class Hatirlatma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HatirlatmaGunu",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 3);

            migrationBuilder.AddColumn<bool>(
                name: "HatirlatmaKapali",
                table: "AspNetUsers",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SonHatirlatilanYenileme",
                table: "Abonelikler",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HatirlatmaGunu",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "HatirlatmaKapali",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "SonHatirlatilanYenileme",
                table: "Abonelikler");
        }
    }
}
