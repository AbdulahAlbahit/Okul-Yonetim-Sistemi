using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddModulesAndRefactoring : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OgrenciSinavs_Ogrenci_id",
                table: "OgrenciSinavs");

            migrationBuilder.DropColumn(
                name: "age",
                table: "Ogrencis");

            migrationBuilder.DropColumn(
                name: "sube",
                table: "Ogrencis");

            migrationBuilder.DropColumn(
                name: "Kredi",
                table: "Derss");

            migrationBuilder.AlterColumn<string>(
                name: "GirisNo",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "TokenVersion",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AlterColumn<string>(
                name: "SinifNo",
                table: "Sinifs",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "AkademikYilId",
                table: "Sinifs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Alan",
                table: "Sinifs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "Genel");

            migrationBuilder.AddColumn<int>(
                name: "Kapasite",
                table: "Sinifs",
                type: "int",
                nullable: false,
                defaultValue: 30);

            migrationBuilder.AddColumn<int>(
                name: "Seviye",
                table: "Sinifs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Sube",
                table: "Sinifs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DersAtamaId",
                table: "Sinavs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonemId",
                table: "Sinavs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "SinavTarihi",
                table: "Sinavs",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "Sinif_Id",
                table: "Sinavs",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DonemId",
                table: "Programs",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UzmanAlani",
                table: "Personels",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "DersId",
                table: "Personels",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<DateOnly>(
                name: "DogumTarihi",
                table: "Ogrencis",
                type: "date",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "DersAdi",
                table: "Derss",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateTable(
                name: "AkademikYillar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    BaslangicTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    BitisTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AkademikYillar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    GirisNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Islem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Detay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Bildirimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    GonderenPersonelId = table.Column<int>(type: "int", nullable: true),
                    GonderenUserId = table.Column<int>(type: "int", nullable: true),
                    Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Mesaj = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tip = table.Column<int>(type: "int", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bildirimler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bildirimler_Personels_GonderenPersonelId",
                        column: x => x.GonderenPersonelId,
                        principalTable: "Personels",
                        principalColumn: "PerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bildirimler_Users_GonderenUserId",
                        column: x => x.GonderenUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bildirimler_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Duyurular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icerik = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YayinTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GecerlilikTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    HedefRol = table.Column<int>(type: "int", nullable: true),
                    YayinlayanPersonelId = table.Column<int>(type: "int", nullable: true),
                    YayinlayanUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Duyurular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Duyurular_Personels_YayinlayanPersonelId",
                        column: x => x.YayinlayanPersonelId,
                        principalTable: "Personels",
                        principalColumn: "PerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Duyurular_Users_YayinlayanUserId",
                        column: x => x.YayinlayanUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DersAtamalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    SinifId = table.Column<int>(type: "int", nullable: false),
                    AkademikYilId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DersAtamalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DersAtamalar_AkademikYillar_AkademikYilId",
                        column: x => x.AkademikYilId,
                        principalTable: "AkademikYillar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DersAtamalar_Derss_DersId",
                        column: x => x.DersId,
                        principalTable: "Derss",
                        principalColumn: "Ders_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DersAtamalar_Personels_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personels",
                        principalColumn: "PerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DersAtamalar_Sinifs_SinifId",
                        column: x => x.SinifId,
                        principalTable: "Sinifs",
                        principalColumn: "Sinif_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Donemler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaslangicTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    BitisTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    AkademikYilId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Donemler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Donemler_AkademikYillar_AkademikYilId",
                        column: x => x.AkademikYilId,
                        principalTable: "AkademikYillar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Mufredatlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AkademikYilId = table.Column<int>(type: "int", nullable: false),
                    Seviye = table.Column<int>(type: "int", nullable: false),
                    Alan = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DersId = table.Column<int>(type: "int", nullable: false),
                    HaftalikSaat = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mufredatlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mufredatlar_AkademikYillar_AkademikYilId",
                        column: x => x.AkademikYilId,
                        principalTable: "AkademikYillar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Mufredatlar_Derss_DersId",
                        column: x => x.DersId,
                        principalTable: "Derss",
                        principalColumn: "Ders_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OgrenciKayitlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    SinifId = table.Column<int>(type: "int", nullable: false),
                    AkademikYilId = table.Column<int>(type: "int", nullable: false),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OgrenciKayitlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OgrenciKayitlar_AkademikYillar_AkademikYilId",
                        column: x => x.AkademikYilId,
                        principalTable: "AkademikYillar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OgrenciKayitlar_Ogrencis_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Ogrencis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OgrenciKayitlar_Sinifs_SinifId",
                        column: x => x.SinifId,
                        principalTable: "Sinifs",
                        principalColumn: "Sinif_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DuyuruSiniflar",
                columns: table => new
                {
                    DuyuruId = table.Column<int>(type: "int", nullable: false),
                    SinifId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuyuruSiniflar", x => new { x.DuyuruId, x.SinifId });
                    table.ForeignKey(
                        name: "FK_DuyuruSiniflar_Duyurular_DuyuruId",
                        column: x => x.DuyuruId,
                        principalTable: "Duyurular",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DuyuruSiniflar_Sinifs_SinifId",
                        column: x => x.SinifId,
                        principalTable: "Sinifs",
                        principalColumn: "Sinif_Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Devamsizliklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OgrenciId = table.Column<int>(type: "int", nullable: false),
                    DonemId = table.Column<int>(type: "int", nullable: false),
                    DersId = table.Column<int>(type: "int", nullable: true),
                    Tarih = table.Column<DateOnly>(type: "date", nullable: false),
                    Tur = table.Column<int>(type: "int", nullable: false),
                    Sure = table.Column<int>(type: "int", nullable: false),
                    GunKarsiligi = table.Column<float>(type: "real", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KaydedenPersonelId = table.Column<int>(type: "int", nullable: true),
                    KaydedenUserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devamsizliklar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Devamsizliklar_Derss_DersId",
                        column: x => x.DersId,
                        principalTable: "Derss",
                        principalColumn: "Ders_Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devamsizliklar_Donemler_DonemId",
                        column: x => x.DonemId,
                        principalTable: "Donemler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devamsizliklar_Ogrencis_OgrenciId",
                        column: x => x.OgrenciId,
                        principalTable: "Ogrencis",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devamsizliklar_Personels_KaydedenPersonelId",
                        column: x => x.KaydedenPersonelId,
                        principalTable: "Personels",
                        principalColumn: "PerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Devamsizliklar_Users_KaydedenUserId",
                        column: x => x.KaydedenUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Users_GirisNo",
                table: "Users",
                column: "GirisNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sinifs_AkademikYilId",
                table: "Sinifs",
                column: "AkademikYilId");

            migrationBuilder.CreateIndex(
                name: "IX_Sinifs_SinifNo_AkademikYilId",
                table: "Sinifs",
                columns: new[] { "SinifNo", "AkademikYilId" },
                unique: true,
                filter: "[AkademikYilId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Sinavs_DersAtamaId",
                table: "Sinavs",
                column: "DersAtamaId");

            migrationBuilder.CreateIndex(
                name: "IX_Sinavs_DonemId",
                table: "Sinavs",
                column: "DonemId");

            migrationBuilder.CreateIndex(
                name: "IX_Sinavs_Sinif_Id",
                table: "Sinavs",
                column: "Sinif_Id");

            migrationBuilder.CreateIndex(
                name: "IX_Programs_DonemId",
                table: "Programs",
                column: "DonemId");

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciSinavs_Ogrenci_id_Sinav_id",
                table: "OgrenciSinavs",
                columns: new[] { "Ogrenci_id", "Sinav_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Derss_DersAdi",
                table: "Derss",
                column: "DersAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AkademikYillar_Ad",
                table: "AkademikYillar",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_GonderenPersonelId",
                table: "Bildirimler",
                column: "GonderenPersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_GonderenUserId",
                table: "Bildirimler",
                column: "GonderenUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Bildirimler_UserId",
                table: "Bildirimler",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAtamalar_AkademikYilId",
                table: "DersAtamalar",
                column: "AkademikYilId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAtamalar_DersId",
                table: "DersAtamalar",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAtamalar_PersonelId",
                table: "DersAtamalar",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_DersAtamalar_SinifId_DersId_AkademikYilId",
                table: "DersAtamalar",
                columns: new[] { "SinifId", "DersId", "AkademikYilId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devamsizliklar_DersId",
                table: "Devamsizliklar",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_Devamsizliklar_DonemId",
                table: "Devamsizliklar",
                column: "DonemId");

            migrationBuilder.CreateIndex(
                name: "IX_Devamsizliklar_KaydedenPersonelId",
                table: "Devamsizliklar",
                column: "KaydedenPersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_Devamsizliklar_KaydedenUserId",
                table: "Devamsizliklar",
                column: "KaydedenUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Devamsizliklar_OgrenciId",
                table: "Devamsizliklar",
                column: "OgrenciId");

            migrationBuilder.CreateIndex(
                name: "IX_Donemler_AkademikYilId",
                table: "Donemler",
                column: "AkademikYilId");

            migrationBuilder.CreateIndex(
                name: "IX_Duyurular_YayinlayanPersonelId",
                table: "Duyurular",
                column: "YayinlayanPersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_Duyurular_YayinlayanUserId",
                table: "Duyurular",
                column: "YayinlayanUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DuyuruSiniflar_SinifId",
                table: "DuyuruSiniflar",
                column: "SinifId");

            migrationBuilder.CreateIndex(
                name: "IX_Mufredatlar_AkademikYilId_Seviye_Alan_DersId",
                table: "Mufredatlar",
                columns: new[] { "AkademikYilId", "Seviye", "Alan", "DersId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mufredatlar_DersId",
                table: "Mufredatlar",
                column: "DersId");

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciKayitlar_AkademikYilId",
                table: "OgrenciKayitlar",
                column: "AkademikYilId");

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciKayitlar_OgrenciId_AkademikYilId",
                table: "OgrenciKayitlar",
                columns: new[] { "OgrenciId", "AkademikYilId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciKayitlar_SinifId",
                table: "OgrenciKayitlar",
                column: "SinifId");

            migrationBuilder.AddForeignKey(
                name: "FK_Programs_Donemler_DonemId",
                table: "Programs",
                column: "DonemId",
                principalTable: "Donemler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Sinavs_DersAtamalar_DersAtamaId",
                table: "Sinavs",
                column: "DersAtamaId",
                principalTable: "DersAtamalar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sinavs_Donemler_DonemId",
                table: "Sinavs",
                column: "DonemId",
                principalTable: "Donemler",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Sinavs_Sinifs_Sinif_Id",
                table: "Sinavs",
                column: "Sinif_Id",
                principalTable: "Sinifs",
                principalColumn: "Sinif_Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sinifs_AkademikYillar_AkademikYilId",
                table: "Sinifs",
                column: "AkademikYilId",
                principalTable: "AkademikYillar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Programs_Donemler_DonemId",
                table: "Programs");

            migrationBuilder.DropForeignKey(
                name: "FK_Sinavs_DersAtamalar_DersAtamaId",
                table: "Sinavs");

            migrationBuilder.DropForeignKey(
                name: "FK_Sinavs_Donemler_DonemId",
                table: "Sinavs");

            migrationBuilder.DropForeignKey(
                name: "FK_Sinavs_Sinifs_Sinif_Id",
                table: "Sinavs");

            migrationBuilder.DropForeignKey(
                name: "FK_Sinifs_AkademikYillar_AkademikYilId",
                table: "Sinifs");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "Bildirimler");

            migrationBuilder.DropTable(
                name: "DersAtamalar");

            migrationBuilder.DropTable(
                name: "Devamsizliklar");

            migrationBuilder.DropTable(
                name: "DuyuruSiniflar");

            migrationBuilder.DropTable(
                name: "Mufredatlar");

            migrationBuilder.DropTable(
                name: "OgrenciKayitlar");

            migrationBuilder.DropTable(
                name: "Donemler");

            migrationBuilder.DropTable(
                name: "Duyurular");

            migrationBuilder.DropTable(
                name: "AkademikYillar");

            migrationBuilder.DropIndex(
                name: "IX_Users_GirisNo",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Sinifs_AkademikYilId",
                table: "Sinifs");

            migrationBuilder.DropIndex(
                name: "IX_Sinifs_SinifNo_AkademikYilId",
                table: "Sinifs");

            migrationBuilder.DropIndex(
                name: "IX_Sinavs_DersAtamaId",
                table: "Sinavs");

            migrationBuilder.DropIndex(
                name: "IX_Sinavs_DonemId",
                table: "Sinavs");

            migrationBuilder.DropIndex(
                name: "IX_Sinavs_Sinif_Id",
                table: "Sinavs");

            migrationBuilder.DropIndex(
                name: "IX_Programs_DonemId",
                table: "Programs");

            migrationBuilder.DropIndex(
                name: "IX_OgrenciSinavs_Ogrenci_id_Sinav_id",
                table: "OgrenciSinavs");

            migrationBuilder.DropIndex(
                name: "IX_Derss_DersAdi",
                table: "Derss");

            migrationBuilder.DropColumn(
                name: "TokenVersion",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AkademikYilId",
                table: "Sinifs");

            migrationBuilder.DropColumn(
                name: "Alan",
                table: "Sinifs");

            migrationBuilder.DropColumn(
                name: "Kapasite",
                table: "Sinifs");

            migrationBuilder.DropColumn(
                name: "Seviye",
                table: "Sinifs");

            migrationBuilder.DropColumn(
                name: "Sube",
                table: "Sinifs");

            migrationBuilder.DropColumn(
                name: "DersAtamaId",
                table: "Sinavs");

            migrationBuilder.DropColumn(
                name: "DonemId",
                table: "Sinavs");

            migrationBuilder.DropColumn(
                name: "SinavTarihi",
                table: "Sinavs");

            migrationBuilder.DropColumn(
                name: "Sinif_Id",
                table: "Sinavs");

            migrationBuilder.DropColumn(
                name: "DonemId",
                table: "Programs");

            migrationBuilder.DropColumn(
                name: "DogumTarihi",
                table: "Ogrencis");

            migrationBuilder.AlterColumn<string>(
                name: "GirisNo",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "SinifNo",
                table: "Sinifs",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "UzmanAlani",
                table: "Personels",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DersId",
                table: "Personels",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "age",
                table: "Ogrencis",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "sube",
                table: "Ogrencis",
                type: "nvarchar(1)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "DersAdi",
                table: "Derss",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<int>(
                name: "Kredi",
                table: "Derss",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OgrenciSinavs_Ogrenci_id",
                table: "OgrenciSinavs",
                column: "Ogrenci_id");
        }
    }
}
