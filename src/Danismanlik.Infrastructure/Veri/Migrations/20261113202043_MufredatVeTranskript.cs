using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Danismanlik.Infrastructure.Veri.Migrations
{
    /// <inheritdoc />
    public partial class MufredatVeTranskript : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    BolumId = table.Column<int>(type: "int", nullable: false),
                    Yariyil = table.Column<byte>(type: "tinyint", nullable: false),
                    Tur = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Teorik = table.Column<byte>(type: "tinyint", nullable: false),
                    Uygulama = table.Column<byte>(type: "tinyint", nullable: false),
                    Kredi = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    Akts = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ders_Bolum_BolumId",
                        column: x => x.BolumId,
                        principalTable: "Bolum",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SecmeliKurali",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BolumId = table.Column<int>(type: "int", nullable: false),
                    Yariyil = table.Column<byte>(type: "tinyint", nullable: false),
                    Tur = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    GerekenAdet = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SecmeliKurali", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SecmeliKurali_Bolum_BolumId",
                        column: x => x.BolumId,
                        principalTable: "Bolum",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OgrenciDers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    AkademikYil = table.Column<string>(type: "nvarchar(9)", maxLength: 9, nullable: false),
                    Donem = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    HarfNotu = table.Column<string>(type: "nvarchar(4)", maxLength: 4, nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OgrenciDers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OgrenciDers_Ders_DersId",
                        column: x => x.DersId,
                        principalTable: "Ders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OgrenciDers_Ogrenci_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Ogrenci",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ders_BolumId_Kod",
                table: "Ders",
                columns: new[] { "BolumId", "Kod" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciDers_DersId",
                table: "OgrenciDers",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciDers_OgrenciId_DersId_AkademikYil_Donem",
                table: "OgrenciDers",
                columns: new[] { "OgrenciId", "DersId", "AkademikYil", "Donem" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SecmeliKurali_BolumId_Yariyil_Tur",
                table: "SecmeliKurali",
                columns: new[] { "BolumId", "Yariyil", "Tur" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OgrenciDers");

            migrationBuilder.DropTable(
                name: "SecmeliKurali");

            migrationBuilder.DropTable(
                name: "Ders");
        }
    }
}
