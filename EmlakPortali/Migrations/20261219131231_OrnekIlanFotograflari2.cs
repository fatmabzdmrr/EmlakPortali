using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class OrnekIlanFotograflari2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ListingPhotos",
                columns: new[] { "Id", "Caption", "Created", "Credit", "DisplayOrder", "FilePath", "IsActive", "IsCover", "ListingId", "Updated" },
                values: new object[,]
                {
                    { 143, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851425)", 1, "img/ilanlar/arsa-dosemealti/01.jpg", true, true, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 144, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851426)", 2, "img/ilanlar/arsa-dosemealti/02.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 145, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851427)", 3, "img/ilanlar/arsa-dosemealti/03.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 146, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851428)", 4, "img/ilanlar/arsa-dosemealti/04.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 147, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851429)", 5, "img/ilanlar/arsa-dosemealti/05.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 148, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851430)", 6, "img/ilanlar/arsa-dosemealti/06.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 149, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851431)", 7, "img/ilanlar/arsa-dosemealti/07.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 150, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851432)", 8, "img/ilanlar/arsa-dosemealti/08.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 151, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851433)", 9, "img/ilanlar/arsa-dosemealti/09.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 152, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851434)", 10, "img/ilanlar/arsa-dosemealti/10.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 153, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851435)", 11, "img/ilanlar/arsa-dosemealti/11.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 154, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851436)", 12, "img/ilanlar/arsa-dosemealti/12.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 155, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851437)", 13, "img/ilanlar/arsa-dosemealti/13.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 156, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851420)", 14, "img/ilanlar/arsa-dosemealti/14.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 157, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Kurt / Pexels (pexels.com/photo/19851421)", 15, "img/ilanlar/arsa-dosemealti/15.jpg", true, false, 13, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 158, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075388)", 1, "img/ilanlar/yazlik-bodrum/01.jpg", true, true, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 159, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075380)", 2, "img/ilanlar/yazlik-bodrum/02.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 160, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075381)", 3, "img/ilanlar/yazlik-bodrum/03.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 161, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075382)", 4, "img/ilanlar/yazlik-bodrum/04.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 162, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075383)", 5, "img/ilanlar/yazlik-bodrum/05.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 163, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075384)", 6, "img/ilanlar/yazlik-bodrum/06.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 164, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075385)", 7, "img/ilanlar/yazlik-bodrum/07.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 165, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075386)", 8, "img/ilanlar/yazlik-bodrum/08.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 166, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075387)", 9, "img/ilanlar/yazlik-bodrum/09.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 167, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Ahmet Çötür / Pexels (pexels.com/photo/19075389)", 10, "img/ilanlar/yazlik-bodrum/10.jpg", true, false, 15, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 168, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068356)", 1, "img/ilanlar/dukkan-alsancak/01.jpg", true, true, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 169, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068357)", 2, "img/ilanlar/dukkan-alsancak/02.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 170, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068358)", 3, "img/ilanlar/dukkan-alsancak/03.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 171, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068359)", 4, "img/ilanlar/dukkan-alsancak/04.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 172, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068360)", 5, "img/ilanlar/dukkan-alsancak/05.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 173, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068361)", 6, "img/ilanlar/dukkan-alsancak/06.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 174, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068362)", 7, "img/ilanlar/dukkan-alsancak/07.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 175, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068363)", 8, "img/ilanlar/dukkan-alsancak/08.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 176, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068364)", 9, "img/ilanlar/dukkan-alsancak/09.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 177, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068366)", 10, "img/ilanlar/dukkan-alsancak/10.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 178, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068367)", 11, "img/ilanlar/dukkan-alsancak/11.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 179, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068368)", 12, "img/ilanlar/dukkan-alsancak/12.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 180, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068369)", 13, "img/ilanlar/dukkan-alsancak/13.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 181, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068371)", 14, "img/ilanlar/dukkan-alsancak/14.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 182, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/13068374)", 15, "img/ilanlar/dukkan-alsancak/15.jpg", true, false, 9, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Description", "GrossArea", "Title", "ZoningStatus" },
                values: new object[] { "Döşemealtı Yeşilbayır'da, fidancılık ve seracılığın yoğun olduğu bölgede, yola cepheli 12.500 m² tarım arazisi. Arazi parsellere ayrılmış olup şu anda süs bitkisi fidanlığı olarak kullanılmaktadır.\n\nElektrik ve su hattı arsa sınırına kadar gelmektedir. Arazi içi stabilize yollar ve sulama sistemi mevcuttur; düz ve kullanışlı bir parseldir. Tek tapu, hisse yoktur.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", 12500, "Döşemealtı'nda Yola Cepheli 12.500 m² Tarım Arazisi (Fidanlık)", "Tarım Arazisi" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Description", "InComplex", "Title" },
                values: new object[] { "Gümüşlük'ün ünlü gün batımı manzarasına sahip, denize 300 metre mesafede, taş cepheli müstakil 3+1 yazlık ev. Özel yüzme havuzu, adalara bakan geniş teras, pergolalı oturma alanı ve bahçe mevcuttur.\n\nEv eşyalı olarak satılmaktadır. Klima, güneş enerjisi ve otopark bulunur. Restoranlar ve iskele yürüme mesafesindedir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", false, "Bodrum Gümüşlük'te Deniz Manzaralı Özel Havuzlu 3+1 Yazlık" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 143);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 144);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 145);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 146);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 147);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 148);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 149);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 150);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 151);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 152);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 153);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 154);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 155);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 156);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 157);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 158);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 159);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 160);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 161);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 162);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 163);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 164);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 165);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 166);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 167);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 168);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 169);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 170);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 171);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 172);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 173);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 174);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 175);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 176);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 177);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 178);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 179);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 180);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 181);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 182);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Description", "GrossArea", "Title", "ZoningStatus" },
                values: new object[] { "Döşemealtı Yeşilbayır'da, villa projeleriyle gelişen bölgede, yola cepheli 1.250 m² imarlı arsa. Emsal 0,30 olup iki katlı villa yapımına uygundur.\n\nElektrik ve su hattı arsa sınırına kadar gelmektedir. Toros Dağları manzaralı, düz ve kullanışlı bir parseldir. Tek tapu, hisse yoktur.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", 1250, "Döşemealtı'nda Villa İmarlı 1.250 m² Satılık Arsa", "Villa İmarlı (Emsal 0,30)" });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Description", "InComplex", "Title" },
                values: new object[] { "Gümüşlük'ün ünlü gün batımı manzarasına sahip, denize 300 metre mesafede, ortak havuzlu küçük bir sitede 3+1 yazlık ev. Geniş teras ve bahçe kullanımı mevcuttur.\n\nEv eşyalı olarak satılmaktadır. Klima, güneş enerjisi ve otopark bulunur. Restoranlar ve iskele yürüme mesafesindedir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", true, "Bodrum Gümüşlük'te Denize 300 m Bahçeli 3+1 Yazlık" });
        }
    }
}
