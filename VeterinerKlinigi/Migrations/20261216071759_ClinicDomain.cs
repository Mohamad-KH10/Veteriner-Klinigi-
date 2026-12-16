using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VeterinerKlinigi.Migrations
{
    /// <inheritdoc />
    public partial class ClinicDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hayvanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SahipId = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Breed = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Species = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "date", nullable: false),
                    Weight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hayvanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hayvanlar_AspNetUsers_SahipId",
                        column: x => x.SahipId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hekimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    AdSoyad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Uzmanlik = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hekimler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hekimler_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Hizmetler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HizmetAdi = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Sure = table.Column<int>(type: "integer", nullable: false),
                    Ucret = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hizmetler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Klinikler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Adres = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    Telefon = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Eposta = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Klinikler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KlinikSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Gun = table.Column<int>(type: "integer", nullable: false),
                    Baslangic = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    Bitis = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    AcikMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlinikSaatleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AsiKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HayvanId = table.Column<int>(type: "integer", nullable: false),
                    AsiAdi = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    YapildigiTarih = table.Column<DateOnly>(type: "date", nullable: false),
                    SonrakiDoz = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsiKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsiKayitlari_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HekimSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HekimId = table.Column<int>(type: "integer", nullable: false),
                    Gun = table.Column<int>(type: "integer", nullable: false),
                    Baslangic = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    Bitis = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    AcikMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HekimSaatleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HekimSaatleri_Hekimler_HekimId",
                        column: x => x.HekimId,
                        principalTable: "Hekimler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HekimHizmet",
                columns: table => new
                {
                    HekimId = table.Column<int>(type: "integer", nullable: false),
                    HizmetId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HekimHizmet", x => new { x.HekimId, x.HizmetId });
                    table.ForeignKey(
                        name: "FK_HekimHizmet_Hekimler_HekimId",
                        column: x => x.HekimId,
                        principalTable: "Hekimler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HekimHizmet_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HayvanId = table.Column<int>(type: "integer", nullable: false),
                    HizmetId = table.Column<int>(type: "integer", nullable: false),
                    HekimId = table.Column<int>(type: "integer", nullable: false),
                    Baslangic = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Bitis = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Sure = table.Column<int>(type: "integer", nullable: false),
                    Ucret = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    Durum = table.Column<int>(type: "integer", nullable: false),
                    MuayeneNotu = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Randevular_Hayvanlar_HayvanId",
                        column: x => x.HayvanId,
                        principalTable: "Hayvanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Hekimler_HekimId",
                        column: x => x.HekimId,
                        principalTable: "Hekimler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Hizmetler",
                columns: new[] { "Id", "Aciklama", "AktifMi", "HizmetAdi", "Sure", "Ucret" },
                values: new object[,]
                {
                    { 1, "Genel sağlık kontrolü", true, "Genel Muayene", 30, 750m },
                    { 2, "Aşı planı ve takibi", true, "Aşılama", 15, 450m },
                    { 3, "Cerrahi değerlendirme ve işlem", true, "Kısırlaştırma", 120, 4000m },
                    { 4, "Ağız ve diş bakımı", true, "Diş Sağlığı", 60, 1500m },
                    { 5, "Tahlil ve tanı desteği", true, "Laboratuvar", 30, 600m },
                    { 6, "Klinik gözlem ve takip", true, "Yatılı Tedavi", 60, 1000m },
                    { 7, "Temizlik ve bakım", true, "Bakım ve Kuaför", 45, 650m },
                    { 8, "Beslenme planı ve kilo takibi", true, "Beslenme Danışmanlığı", 30, 500m }
                });

            migrationBuilder.InsertData(
                table: "KlinikSaatleri",
                columns: new[] { "Id", "AcikMi", "Baslangic", "Bitis", "Gun" },
                values: new object[,]
                {
                    { 1, false, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 0 },
                    { 2, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 1 },
                    { 3, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 2 },
                    { 4, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 3 },
                    { 5, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 4 },
                    { 6, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 5 },
                    { 7, true, new TimeOnly(9, 0, 0), new TimeOnly(18, 0, 0), 6 }
                });

            migrationBuilder.InsertData(
                table: "Klinikler",
                columns: new[] { "Id", "Ad", "Adres", "Eposta", "Telefon" },
                values: new object[] { 1, "Veteriner Kliniği", "", "", "" });

            migrationBuilder.CreateIndex(
                name: "IX_AsiKayitlari_HayvanId",
                table: "AsiKayitlari",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Hayvanlar_SahipId",
                table: "Hayvanlar",
                column: "SahipId");

            migrationBuilder.CreateIndex(
                name: "IX_HekimHizmet_HizmetId",
                table: "HekimHizmet",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_Hekimler_UserId",
                table: "Hekimler",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HekimSaatleri_HekimId_Gun",
                table: "HekimSaatleri",
                columns: new[] { "HekimId", "Gun" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_KlinikSaatleri_Gun",
                table: "KlinikSaatleri",
                column: "Gun",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HayvanId",
                table: "Randevular",
                column: "HayvanId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HekimId_Baslangic",
                table: "Randevular",
                columns: new[] { "HekimId", "Baslangic" });

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HizmetId",
                table: "Randevular",
                column: "HizmetId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsiKayitlari");

            migrationBuilder.DropTable(
                name: "HekimHizmet");

            migrationBuilder.DropTable(
                name: "HekimSaatleri");

            migrationBuilder.DropTable(
                name: "Klinikler");

            migrationBuilder.DropTable(
                name: "KlinikSaatleri");

            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "Hayvanlar");

            migrationBuilder.DropTable(
                name: "Hekimler");

            migrationBuilder.DropTable(
                name: "Hizmetler");
        }
    }
}
