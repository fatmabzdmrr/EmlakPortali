using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class DemoIcerikTemizligi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "ListingRequests",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { null, "Konyaaltı Sahili 2,5 km; alışveriş merkezi 3 km; özel okullar 1,5 km; Antalya Havalimanı 25 dk" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { null, "Finans Merkezi 600 m; Metro (M4) 900 m; alışveriş merkezi 1 km; TEM bağlantısı 2 km" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { null, "Bayraklı Metro 500 m; iş kuleleri bölgesi 400 m; Alsancak 10 dk; Karşıyaka iskelesi 15 dk" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { null, "Lara Plajı 2 km; alışveriş merkezi 1,2 km; tramvay durağı 800 m; okullar 500 m" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { null, "Gayrettepe Metro 400 m; Zincirlikuyu Metrobüs 1 km; alışveriş merkezi 1,5 km" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { null, "Tramvay durağı 700 m; alışveriş merkezi 5 km; okullar 400 m" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Address",
                value: null);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Address",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "ListingRequests",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { "Hurma Mah. Akdeniz Bulvarı yakını", "Konyaaltı Sahili 2,5 km; Migros AVM 3 km; özel okullar 1,5 km; Antalya Havalimanı 25 dk" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Address",
                value: "Ovacık Mah. Hisar Yolu üzeri");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { "Barbaros Mah. Begonya Sok.", "Finans Merkezi 600 m; Metro (M4) 900 m; Watergarden AVM 1 km; TEM bağlantısı 2 km" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { "Adalet Mah. Manas Bulvarı", "Bayraklı Metro 500 m; Folkart Towers 400 m; Alsancak 10 dk; Karşıyaka iskelesi 15 dk" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { "Fener Mah. Tekelioğlu Cad. yakını", "Lara Plajı 2 km; TerraCity AVM 1,2 km; tramvay durağı 800 m; okullar 500 m" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Address",
                value: "Ayrancı Mah. Hoşdere Cad. yakını");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { "Esentepe Mah. Büyükdere Cad.", "Gayrettepe Metro 400 m; Zincirlikuyu Metrobüs 1 km; Zorlu Center 1,5 km" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Address",
                value: "Elmalı Mah. Atatürk Cad. yakını");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Address",
                value: "Alsancak Mah. Kıbrıs Şehitleri Cad. yakını");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Address",
                value: "Kızıltoprak Mah. Aspendos Bulvarı yakını");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Address", "NearbyPlaces" },
                values: new object[] { "Batıkent Mah. Çevre Yolu yakını", "Tramvay durağı 700 m; Espark AVM 5 km; okullar 400 m" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Address",
                value: "Görükle Mah. Üniversite Cad. yakını");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Address",
                value: "Yeşilbayır Mah. Ada 112 Parsel 7");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Address",
                value: "Ören Yolu üzeri");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Address",
                value: "Gümüşlük Mah. Sahil yolu yakını");

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Address",
                value: "Namık Kemal Mah. taş evler bölgesi");
        }
    }
}
