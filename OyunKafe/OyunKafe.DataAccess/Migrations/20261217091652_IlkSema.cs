using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OyunKafe.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkSema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Masalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    DoluMu = table.Column<bool>(type: "INTEGER", nullable: false),
                    SaatlikUcret = table.Column<decimal>(type: "TEXT", nullable: false),
                    MasaTuru = table.Column<string>(type: "TEXT", maxLength: 13, nullable: false),
                    EkranKarti = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    KonsolModeli = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    EkKolUcreti = table.Column<decimal>(type: "TEXT", nullable: true),
                    KolSayisi = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Kategori = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Fiyat = table.Column<decimal>(type: "TEXT", nullable: false),
                    StokAdedi = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Oturumlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MasaId = table.Column<int>(type: "INTEGER", nullable: false),
                    MusteriId = table.Column<int>(type: "INTEGER", nullable: true),
                    BaslangicZamani = table.Column<DateTime>(type: "TEXT", nullable: false),
                    BitisZamani = table.Column<DateTime>(type: "TEXT", nullable: true),
                    MasaUcreti = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Oturumlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Oturumlar_Masalar_MasaId",
                        column: x => x.MasaId,
                        principalTable: "Masalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Oturumlar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "OturumUrunleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OturumId = table.Column<int>(type: "INTEGER", nullable: false),
                    UrunId = table.Column<int>(type: "INTEGER", nullable: false),
                    Adet = table.Column<int>(type: "INTEGER", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OturumUrunleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OturumUrunleri_Oturumlar_OturumId",
                        column: x => x.OturumId,
                        principalTable: "Oturumlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OturumUrunleri_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Masalar",
                columns: new[] { "Id", "Ad", "DoluMu", "EkranKarti", "MasaTuru", "SaatlikUcret" },
                values: new object[,]
                {
                    { 1, "PC-1", false, "RTX 4060", "PC", 40m },
                    { 2, "PC-2", false, "RTX 4060", "PC", 40m },
                    { 3, "PC-3", false, "RTX 4070", "PC", 50m },
                    { 4, "PC-4", false, "RTX 4070", "PC", 50m }
                });

            migrationBuilder.InsertData(
                table: "Masalar",
                columns: new[] { "Id", "Ad", "DoluMu", "EkKolUcreti", "KolSayisi", "KonsolModeli", "MasaTuru", "SaatlikUcret" },
                values: new object[,]
                {
                    { 5, "PS-1", false, 20m, 2, "PS5", "PlayStation", 80m },
                    { 6, "PS-2", false, 20m, 2, "PS5", "PlayStation", 80m },
                    { 7, "PS-3", false, 15m, 2, "PS4", "PlayStation", 60m }
                });

            migrationBuilder.InsertData(
                table: "Musteriler",
                columns: new[] { "Id", "AdSoyad", "KayitTarihi", "Telefon" },
                values: new object[,]
                {
                    { 1, "Ahmet Yılmaz", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "0555 111 22 33" },
                    { 2, "Mehmet Kaya", new DateTime(2026, 12, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "0555 444 55 66" }
                });

            migrationBuilder.InsertData(
                table: "Urunler",
                columns: new[] { "Id", "Ad", "Fiyat", "Kategori", "StokAdedi" },
                values: new object[,]
                {
                    { 1, "Çay", 15m, "İçecek", 200 },
                    { 2, "Türk Kahvesi", 40m, "İçecek", 100 },
                    { 3, "Kola", 35m, "İçecek", 60 },
                    { 4, "Su", 10m, "İçecek", 120 },
                    { 5, "Kaşarlı Tost", 70m, "Yiyecek", 40 },
                    { 6, "Cips", 30m, "Atıştırmalık", 50 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_MasaId",
                table: "Oturumlar",
                column: "MasaId");

            migrationBuilder.CreateIndex(
                name: "IX_Oturumlar_MusteriId",
                table: "Oturumlar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_OturumUrunleri_OturumId",
                table: "OturumUrunleri",
                column: "OturumId");

            migrationBuilder.CreateIndex(
                name: "IX_OturumUrunleri_UrunId",
                table: "OturumUrunleri",
                column: "UrunId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OturumUrunleri");

            migrationBuilder.DropTable(
                name: "Oturumlar");

            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropTable(
                name: "Masalar");

            migrationBuilder.DropTable(
                name: "Musteriler");
        }
    }
}
