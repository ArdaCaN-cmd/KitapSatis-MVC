using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class KitaplarTablosuEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KitapKayıtları_KitapTurleri_KitapTuruId",
                table: "KitapKayıtları");

            migrationBuilder.DropPrimaryKey(
                name: "PK_KitapKayıtları",
                table: "KitapKayıtları");

            migrationBuilder.RenameTable(
                name: "KitapKayıtları",
                newName: "Kitap");

            migrationBuilder.RenameIndex(
                name: "IX_KitapKayıtları_KitapTuruId",
                table: "Kitap",
                newName: "IX_Kitap_KitapTuruId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Kitap",
                table: "Kitap",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Kitap_KitapTurleri_KitapTuruId",
                table: "Kitap",
                column: "KitapTuruId",
                principalTable: "KitapTurleri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Kitap_KitapTurleri_KitapTuruId",
                table: "Kitap");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Kitap",
                table: "Kitap");

            migrationBuilder.RenameTable(
                name: "Kitap",
                newName: "KitapKayıtları");

            migrationBuilder.RenameIndex(
                name: "IX_Kitap_KitapTuruId",
                table: "KitapKayıtları",
                newName: "IX_KitapKayıtları_KitapTuruId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_KitapKayıtları",
                table: "KitapKayıtları",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_KitapKayıtları_KitapTurleri_KitapTuruId",
                table: "KitapKayıtları",
                column: "KitapTuruId",
                principalTable: "KitapTurleri",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
