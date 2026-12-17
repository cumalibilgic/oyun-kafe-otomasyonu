using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OyunKafe.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class MasaTransferi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DevredenUcret",
                table: "Oturumlar",
                type: "TEXT",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "MasayaGecisZamani",
                table: "Oturumlar",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DevredenUcret",
                table: "Oturumlar");

            migrationBuilder.DropColumn(
                name: "MasayaGecisZamani",
                table: "Oturumlar");
        }
    }
}
