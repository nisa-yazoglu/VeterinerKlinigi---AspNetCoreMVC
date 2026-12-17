using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinigi.Data.Migrations
{
    /// <inheritdoc />
    public partial class KlinikSaatleriVeMcpAnahtari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "KlinikCalismaSaatleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Gun = table.Column<int>(type: "INTEGER", nullable: false),
                    AcilisSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    KapanisSaati = table.Column<TimeOnly>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KlinikCalismaSaatleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "McpAnahtarlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KullaniciId = table.Column<string>(type: "TEXT", nullable: false),
                    AnahtarOzeti = table.Column<string>(type: "TEXT", nullable: false),
                    Onek = table.Column<string>(type: "TEXT", nullable: false),
                    OlusturulmaZamani = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_McpAnahtarlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_McpAnahtarlari_AspNetUsers_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_KlinikCalismaSaatleri_Gun",
                table: "KlinikCalismaSaatleri",
                column: "Gun",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_McpAnahtarlari_AnahtarOzeti",
                table: "McpAnahtarlari",
                column: "AnahtarOzeti",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_McpAnahtarlari_KullaniciId",
                table: "McpAnahtarlari",
                column: "KullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KlinikCalismaSaatleri");

            migrationBuilder.DropTable(
                name: "McpAnahtarlari");
        }
    }
}
