using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VetKlinik.Migrations
{
    /// <inheritdoc />
    public partial class Iliskiler : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EvcilHayvanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ad = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Tur = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    Irk = table.Column<string>(type: "TEXT", maxLength: 40, nullable: false),
                    DogumTarihi = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    Kilo = table.Column<decimal>(type: "TEXT", nullable: false),
                    SahipId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvcilHayvanlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Veterinerler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AdSoyad = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    Uzmanlik = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    KullaniciId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Veterinerler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AsiKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EvcilHayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    AsiAdi = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    YapildigiTarih = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    SonrakiDoz = table.Column<DateOnly>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_EvcilHayvanlar_EvcilHayvanId",
                        column: x => x.EvcilHayvanId,
                        principalTable: "EvcilHayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HizmetVeteriner",
                columns: table => new
                {
                    HizmetlerId = table.Column<int>(type: "INTEGER", nullable: false),
                    VeterinerlerId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HizmetVeteriner", x => new { x.HizmetlerId, x.VeterinerlerId });
                    table.ForeignKey(
                        name: "FK_HizmetVeteriner_Hizmetler_HizmetlerId",
                        column: x => x.HizmetlerId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HizmetVeteriner_Veterinerler_VeterinerlerId",
                        column: x => x.VeterinerlerId,
                        principalTable: "Veterinerler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Musaitlikler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VeterinerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Gun = table.Column<int>(type: "INTEGER", nullable: false),
                    Baslangic = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    Bitis = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musaitlikler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Musaitlikler_Veterinerler_VeterinerId",
                        column: x => x.VeterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EvcilHayvanId = table.Column<int>(type: "INTEGER", nullable: false),
                    HizmetId = table.Column<int>(type: "INTEGER", nullable: false),
                    VeterinerId = table.Column<int>(type: "INTEGER", nullable: false),
                    Baslangic = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SureDakika = table.Column<int>(type: "INTEGER", nullable: false),
                    Ucret = table.Column<decimal>(type: "TEXT", nullable: false),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    MuayeneNotu = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Randevular_EvcilHayvanlar_EvcilHayvanId",
                        column: x => x.EvcilHayvanId,
                        principalTable: "EvcilHayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Randevular_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Veterinerler_VeterinerId",
                        column: x => x.VeterinerId,
                        principalTable: "Veterinerler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "EvcilHayvanlar",
                columns: new[] { "Id", "Ad", "DogumTarihi", "Irk", "Kilo", "SahipId", "Tur" },
                values: new object[,]
                {
                    { 1, "Pamuk", new DateOnly(2022, 3, 14), "Tekir", 4.2m, "11111111-1111-1111-1111-111111111111", "Kedi" },
                    { 2, "Karabaş", new DateOnly(2020, 7, 1), "Kangal", 38.5m, "11111111-1111-1111-1111-111111111111", "Köpek" },
                    { 3, "Boncuk", new DateOnly(2023, 1, 20), "British Shorthair", 3.8m, "22222222-2222-2222-2222-222222222222", "Kedi" },
                    { 4, "Zeytin", new DateOnly(2021, 11, 5), "Golden Retriever", 29.0m, "22222222-2222-2222-2222-222222222222", "Köpek" },
                    { 5, "Maviş", new DateOnly(2024, 2, 10), "Muhabbet kuşu", 0.04m, "33333333-3333-3333-3333-333333333333", "Kuş" },
                    { 6, "Fıstık", new DateOnly(2023, 6, 18), "Hollanda Lop", 1.7m, "33333333-3333-3333-3333-333333333333", "Tavşan" }
                });

            migrationBuilder.InsertData(
                table: "Hizmetler",
                columns: new[] { "Id", "Ad", "SureDakika", "Ucret" },
                values: new object[,]
                {
                    { 6, "Kan tahlili", 20, 450m },
                    { 7, "Röntgen", 30, 900m },
                    { 8, "Mikroçip takma", 15, 350m }
                });

            migrationBuilder.InsertData(
                table: "Veterinerler",
                columns: new[] { "Id", "AdSoyad", "KullaniciId", "Uzmanlik" },
                values: new object[,]
                {
                    { 1, "Dr. Ayşe Yılmaz", null, "Küçük hayvan" },
                    { 2, "Dr. Mehmet Demir", null, "Cerrahi" },
                    { 3, "Dr. Zeynep Kaya", null, "Dermatoloji" },
                    { 4, "Dr. Can Öztürk", null, "Egzotik hayvan" },
                    { 5, "Dr. Elif Şahin", null, "Radyoloji ve laboratuvar" }
                });

            migrationBuilder.InsertData(
                table: "AsiKayitlari",
                columns: new[] { "Id", "AsiAdi", "EvcilHayvanId", "SonrakiDoz", "YapildigiTarih" },
                values: new object[,]
                {
                    { 1, "Karma aşı", 1, new DateOnly(2026, 12, 20), new DateOnly(2025, 12, 20) },
                    { 2, "Kuduz", 1, new DateOnly(2027, 3, 10), new DateOnly(2026, 3, 10) },
                    { 3, "İç parazit", 1, new DateOnly(2027, 1, 1), new DateOnly(2026, 10, 1) },
                    { 4, "Kuduz", 2, new DateOnly(2027, 5, 15), new DateOnly(2026, 5, 15) },
                    { 5, "Karma aşı (DHPPi)", 2, new DateOnly(2027, 1, 10), new DateOnly(2026, 1, 10) },
                    { 6, "Karma aşı", 3, new DateOnly(2026, 12, 28), new DateOnly(2026, 11, 2) },
                    { 7, "Kuduz", 4, new DateOnly(2027, 8, 20), new DateOnly(2026, 8, 20) },
                    { 8, "Lyme", 4, null, new DateOnly(2026, 9, 1) },
                    { 9, "RHD", 6, new DateOnly(2027, 6, 1), new DateOnly(2026, 6, 1) }
                });

            migrationBuilder.InsertData(
                table: "HizmetVeteriner",
                columns: new[] { "HizmetlerId", "VeterinerlerId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 1, 2 },
                    { 1, 3 },
                    { 1, 4 },
                    { 2, 1 },
                    { 2, 3 },
                    { 2, 4 },
                    { 3, 2 },
                    { 4, 2 },
                    { 5, 1 },
                    { 5, 3 },
                    { 6, 4 },
                    { 6, 5 },
                    { 7, 5 },
                    { 8, 1 }
                });

            migrationBuilder.InsertData(
                table: "Musaitlikler",
                columns: new[] { "Id", "Baslangic", "Bitis", "Gun", "VeterinerId" },
                values: new object[,]
                {
                    { 1, new TimeOnly(9, 0, 0), new TimeOnly(13, 0, 0), 1, 1 },
                    { 2, new TimeOnly(9, 0, 0), new TimeOnly(13, 0, 0), 2, 1 },
                    { 3, new TimeOnly(9, 0, 0), new TimeOnly(13, 0, 0), 3, 1 },
                    { 4, new TimeOnly(9, 0, 0), new TimeOnly(13, 0, 0), 4, 1 },
                    { 5, new TimeOnly(9, 0, 0), new TimeOnly(13, 0, 0), 5, 1 },
                    { 6, new TimeOnly(13, 0, 0), new TimeOnly(18, 0, 0), 1, 2 },
                    { 7, new TimeOnly(13, 0, 0), new TimeOnly(18, 0, 0), 3, 2 },
                    { 8, new TimeOnly(13, 0, 0), new TimeOnly(18, 0, 0), 5, 2 },
                    { 9, new TimeOnly(9, 0, 0), new TimeOnly(17, 0, 0), 2, 3 },
                    { 10, new TimeOnly(9, 0, 0), new TimeOnly(17, 0, 0), 4, 3 },
                    { 11, new TimeOnly(10, 0, 0), new TimeOnly(16, 0, 0), 1, 4 },
                    { 12, new TimeOnly(10, 0, 0), new TimeOnly(16, 0, 0), 4, 4 },
                    { 13, new TimeOnly(10, 0, 0), new TimeOnly(14, 0, 0), 6, 4 },
                    { 14, new TimeOnly(9, 0, 0), new TimeOnly(15, 0, 0), 2, 5 },
                    { 15, new TimeOnly(9, 0, 0), new TimeOnly(15, 0, 0), 3, 5 },
                    { 16, new TimeOnly(9, 0, 0), new TimeOnly(15, 0, 0), 5, 5 }
                });

            migrationBuilder.InsertData(
                table: "Randevular",
                columns: new[] { "Id", "Baslangic", "Durum", "EvcilHayvanId", "HizmetId", "MuayeneNotu", "SureDakika", "Ucret", "VeterinerId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 10, 9, 30, 0, 0, DateTimeKind.Unspecified), 3, 1, 2, "Karma aşı yapıldı. Genel durumu iyi.", 15, 300m, 1 },
                    { 2, new DateTime(2026, 12, 9, 14, 0, 0, 0, DateTimeKind.Unspecified), 3, 2, 4, "Diş taşları temizlendi, iki hafta yumuşak mama önerildi.", 60, 1500m, 2 },
                    { 3, new DateTime(2026, 12, 15, 11, 0, 0, 0, DateTimeKind.Unspecified), 3, 4, 7, "Kalça röntgeni normal.", 30, 900m, 5 },
                    { 4, new DateTime(2026, 12, 3, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, 3, 2, null, 15, 300m, 3 },
                    { 5, new DateTime(2026, 12, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 3, 1, null, 30, 500m, 3 },
                    { 6, new DateTime(2026, 12, 18, 9, 30, 0, 0, DateTimeKind.Unspecified), 1, 5, 6, null, 20, 450m, 5 },
                    { 7, new DateTime(2026, 12, 21, 13, 30, 0, 0, DateTimeKind.Unspecified), 0, 4, 3, null, 90, 3000m, 2 },
                    { 8, new DateTime(2026, 12, 24, 11, 0, 0, 0, DateTimeKind.Unspecified), 0, 6, 1, null, 30, 500m, 4 },
                    { 9, new DateTime(2026, 12, 21, 10, 0, 0, 0, DateTimeKind.Unspecified), 0, 1, 5, null, 45, 600m, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_EvcilHayvanId",
                table: "AsiKayitlari",
                column: "EvcilHayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_HizmetVeteriner_VeterinerlerId",
                table: "HizmetVeteriner",
                column: "VeterinerlerId");

            migrationBuilder.CreateIndex(
                name: "IX_Musaitlikler_VeterinerId",
                table: "Musaitlikler",
                column: "VeterinerId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_EvcilHayvanId",
                table: "Randevular",
                column: "EvcilHayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HizmetId",
                table: "Randevular",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_VeterinerId",
                table: "Randevular",
                column: "VeterinerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsiKayitlari");

            migrationBuilder.DropTable(
                name: "HizmetVeteriner");

            migrationBuilder.DropTable(
                name: "Musaitlikler");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "EvcilHayvanlar");

            migrationBuilder.DropTable(
                name: "Veterinerler");

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Hizmetler",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
