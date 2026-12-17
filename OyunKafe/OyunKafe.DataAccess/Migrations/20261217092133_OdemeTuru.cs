using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OyunKafe.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OdemeTuru : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Odeme",
                table: "Oturumlar",
                type: "TEXT",
                maxLength: 10,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Odeme",
                table: "Oturumlar");
        }
    }
}
