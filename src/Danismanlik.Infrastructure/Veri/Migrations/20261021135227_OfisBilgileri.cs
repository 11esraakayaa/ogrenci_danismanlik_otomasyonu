using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Danismanlik.Infrastructure.Veri.Migrations
{
    /// <inheritdoc />
    public partial class OfisBilgileri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DanismanOfisi",
                columns: table => new
                {
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    Bina = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Kat = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    OdaNo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DahiliTelefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    YolTarifi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SonGuncelleme = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanismanOfisi", x => x.PersonelId);
                    table.ForeignKey(
                        name: "FK_DanismanOfisi_Personel_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OfisSaati",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    Gun = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Baslangic = table.Column<TimeOnly>(type: "time", nullable: false),
                    Bitis = table.Column<TimeOnly>(type: "time", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfisSaati", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfisSaati_Personel_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personel",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_OfisSaati_PersonelId_Gun",
                table: "OfisSaati",
                columns: new[] { "PersonelId", "Gun" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DanismanOfisi");

            migrationBuilder.DropTable(
                name: "OfisSaati");
        }
    }
}
