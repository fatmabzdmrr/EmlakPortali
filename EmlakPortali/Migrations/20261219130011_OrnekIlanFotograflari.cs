using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class OrnekIlanFotograflari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "ListingPhotos",
                columns: new[] { "Id", "Caption", "Created", "Credit", "DisplayOrder", "FilePath", "IsActive", "IsCover", "ListingId", "Updated" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777962)", 1, "img/ilanlar/villa-konyaalti/01.jpg", true, true, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777957)", 2, "img/ilanlar/villa-konyaalti/02.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777953)", 3, "img/ilanlar/villa-konyaalti/03.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777952)", 4, "img/ilanlar/villa-konyaalti/04.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777963)", 5, "img/ilanlar/villa-konyaalti/05.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777964)", 6, "img/ilanlar/villa-konyaalti/06.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777960)", 7, "img/ilanlar/villa-konyaalti/07.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777954)", 8, "img/ilanlar/villa-konyaalti/08.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777956)", 9, "img/ilanlar/villa-konyaalti/09.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777958)", 10, "img/ilanlar/villa-konyaalti/10.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777961)", 11, "img/ilanlar/villa-konyaalti/11.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777944)", 12, "img/ilanlar/villa-konyaalti/12.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777943)", 13, "img/ilanlar/villa-konyaalti/13.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777947)", 14, "img/ilanlar/villa-konyaalti/14.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777945)", 15, "img/ilanlar/villa-konyaalti/15.jpg", true, false, 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777966)", 1, "img/ilanlar/villa-fethiye/01.jpg", true, true, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777965)", 2, "img/ilanlar/villa-fethiye/02.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777968)", 3, "img/ilanlar/villa-fethiye/03.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777969)", 4, "img/ilanlar/villa-fethiye/04.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777967)", 5, "img/ilanlar/villa-fethiye/05.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777971)", 6, "img/ilanlar/villa-fethiye/06.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777972)", 7, "img/ilanlar/villa-fethiye/07.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777973)", 8, "img/ilanlar/villa-fethiye/08.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777976)", 9, "img/ilanlar/villa-fethiye/09.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 25, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777975)", 10, "img/ilanlar/villa-fethiye/10.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 26, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777977)", 11, "img/ilanlar/villa-fethiye/11.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 27, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777979)", 12, "img/ilanlar/villa-fethiye/12.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 28, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777980)", 13, "img/ilanlar/villa-fethiye/13.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 29, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777981)", 14, "img/ilanlar/villa-fethiye/14.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 30, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777983)", 15, "img/ilanlar/villa-fethiye/15.jpg", true, false, 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 31, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404249)", 1, "img/ilanlar/rezidans-atasehir/01.jpg", true, true, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 32, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404252)", 2, "img/ilanlar/rezidans-atasehir/02.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 33, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404273)", 3, "img/ilanlar/rezidans-atasehir/03.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 34, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404279)", 4, "img/ilanlar/rezidans-atasehir/04.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 35, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404261)", 5, "img/ilanlar/rezidans-atasehir/05.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 36, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404262)", 6, "img/ilanlar/rezidans-atasehir/06.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 37, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404264)", 7, "img/ilanlar/rezidans-atasehir/07.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 38, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404267)", 8, "img/ilanlar/rezidans-atasehir/08.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 39, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404272)", 9, "img/ilanlar/rezidans-atasehir/09.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 40, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404274)", 10, "img/ilanlar/rezidans-atasehir/10.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 41, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404276)", 11, "img/ilanlar/rezidans-atasehir/11.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 42, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404277)", 12, "img/ilanlar/rezidans-atasehir/12.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 43, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404269)", 13, "img/ilanlar/rezidans-atasehir/13.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 44, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404270)", 14, "img/ilanlar/rezidans-atasehir/14.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 45, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39404271)", 15, "img/ilanlar/rezidans-atasehir/15.jpg", true, false, 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 46, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383494)", 1, "img/ilanlar/rezidans-bayrakli/01.jpg", true, true, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 47, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383495)", 2, "img/ilanlar/rezidans-bayrakli/02.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 48, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383501)", 3, "img/ilanlar/rezidans-bayrakli/03.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 49, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383498)", 4, "img/ilanlar/rezidans-bayrakli/04.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 50, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383500)", 5, "img/ilanlar/rezidans-bayrakli/05.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 51, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383503)", 6, "img/ilanlar/rezidans-bayrakli/06.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 52, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383504)", 7, "img/ilanlar/rezidans-bayrakli/07.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 53, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383505)", 8, "img/ilanlar/rezidans-bayrakli/08.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 54, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383506)", 9, "img/ilanlar/rezidans-bayrakli/09.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 55, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383507)", 10, "img/ilanlar/rezidans-bayrakli/10.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 56, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383502)", 11, "img/ilanlar/rezidans-bayrakli/11.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 57, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383496)", 12, "img/ilanlar/rezidans-bayrakli/12.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 58, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383497)", 13, "img/ilanlar/rezidans-bayrakli/13.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 59, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383493)", 14, "img/ilanlar/rezidans-bayrakli/14.jpg", true, false, 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 60, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227234)", 1, "img/ilanlar/daire-muratpasa/01.jpg", true, true, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 61, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227235)", 2, "img/ilanlar/daire-muratpasa/02.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 62, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227248)", 3, "img/ilanlar/daire-muratpasa/03.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 63, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227250)", 4, "img/ilanlar/daire-muratpasa/04.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 64, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227249)", 5, "img/ilanlar/daire-muratpasa/05.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 65, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227245)", 6, "img/ilanlar/daire-muratpasa/06.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 66, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227247)", 7, "img/ilanlar/daire-muratpasa/07.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 67, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227246)", 8, "img/ilanlar/daire-muratpasa/08.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 68, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227253)", 9, "img/ilanlar/daire-muratpasa/09.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 69, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227251)", 10, "img/ilanlar/daire-muratpasa/10.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 70, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227252)", 11, "img/ilanlar/daire-muratpasa/11.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 71, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227254)", 12, "img/ilanlar/daire-muratpasa/12.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 72, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227257)", 13, "img/ilanlar/daire-muratpasa/13.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 73, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227242)", 14, "img/ilanlar/daire-muratpasa/14.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 74, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227243)", 15, "img/ilanlar/daire-muratpasa/15.jpg", true, false, 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 75, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383537)", 1, "img/ilanlar/daire-cankaya/01.jpg", true, true, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 76, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383538)", 2, "img/ilanlar/daire-cankaya/02.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 77, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383539)", 3, "img/ilanlar/daire-cankaya/03.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 78, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383540)", 4, "img/ilanlar/daire-cankaya/04.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 79, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383536)", 5, "img/ilanlar/daire-cankaya/05.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 80, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383541)", 6, "img/ilanlar/daire-cankaya/06.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 81, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383544)", 7, "img/ilanlar/daire-cankaya/07.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 82, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383545)", 8, "img/ilanlar/daire-cankaya/08.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 83, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383542)", 9, "img/ilanlar/daire-cankaya/09.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 84, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383543)", 10, "img/ilanlar/daire-cankaya/10.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 85, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383546)", 11, "img/ilanlar/daire-cankaya/11.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 86, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/39383547)", 12, "img/ilanlar/daire-cankaya/12.jpg", true, false, 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 87, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534172)", 1, "img/ilanlar/ofis-sisli/01.jpg", true, true, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 88, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534173)", 2, "img/ilanlar/ofis-sisli/02.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 89, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534175)", 3, "img/ilanlar/ofis-sisli/03.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 90, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534177)", 4, "img/ilanlar/ofis-sisli/04.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 91, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534174)", 5, "img/ilanlar/ofis-sisli/05.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 92, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534176)", 6, "img/ilanlar/ofis-sisli/06.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 93, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534181)", 7, "img/ilanlar/ofis-sisli/07.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 94, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534168)", 8, "img/ilanlar/ofis-sisli/08.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 95, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534169)", 9, "img/ilanlar/ofis-sisli/09.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 96, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534170)", 10, "img/ilanlar/ofis-sisli/10.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 97, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534178)", 11, "img/ilanlar/ofis-sisli/11.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 98, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534185)", 12, "img/ilanlar/ofis-sisli/12.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 99, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534167)", 13, "img/ilanlar/ofis-sisli/13.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 100, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534180)", 14, "img/ilanlar/ofis-sisli/14.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 101, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534166)", 15, "img/ilanlar/ofis-sisli/15.jpg", true, false, 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 102, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534213)", 1, "img/ilanlar/ofis-muratpasa/01.jpg", true, true, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 103, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534215)", 2, "img/ilanlar/ofis-muratpasa/02.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 104, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534216)", 3, "img/ilanlar/ofis-muratpasa/03.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 105, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534210)", 4, "img/ilanlar/ofis-muratpasa/04.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 106, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534211)", 5, "img/ilanlar/ofis-muratpasa/05.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 107, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534208)", 6, "img/ilanlar/ofis-muratpasa/06.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 108, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534209)", 7, "img/ilanlar/ofis-muratpasa/07.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 109, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534217)", 8, "img/ilanlar/ofis-muratpasa/08.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 110, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534221)", 9, "img/ilanlar/ofis-muratpasa/09.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 111, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534222)", 10, "img/ilanlar/ofis-muratpasa/10.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 112, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534224)", 11, "img/ilanlar/ofis-muratpasa/11.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 113, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534223)", 12, "img/ilanlar/ofis-muratpasa/12.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 114, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534225)", 13, "img/ilanlar/ofis-muratpasa/13.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 115, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534231)", 14, "img/ilanlar/ofis-muratpasa/14.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 116, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Max Vakhtbovych / Pexels (pexels.com/photo/7534212)", 15, "img/ilanlar/ofis-muratpasa/15.jpg", true, false, 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 117, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227220)", 1, "img/ilanlar/mustakil-eskisehir/01.jpg", true, true, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 118, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227221)", 2, "img/ilanlar/mustakil-eskisehir/02.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 119, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227217)", 3, "img/ilanlar/mustakil-eskisehir/03.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 120, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227215)", 4, "img/ilanlar/mustakil-eskisehir/04.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 121, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227218)", 5, "img/ilanlar/mustakil-eskisehir/05.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 122, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227214)", 6, "img/ilanlar/mustakil-eskisehir/06.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 123, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227209)", 7, "img/ilanlar/mustakil-eskisehir/07.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 124, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227216)", 8, "img/ilanlar/mustakil-eskisehir/08.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 125, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227213)", 9, "img/ilanlar/mustakil-eskisehir/09.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 126, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227210)", 10, "img/ilanlar/mustakil-eskisehir/10.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 127, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227211)", 11, "img/ilanlar/mustakil-eskisehir/11.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 128, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227204)", 12, "img/ilanlar/mustakil-eskisehir/12.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 129, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227206)", 13, "img/ilanlar/mustakil-eskisehir/13.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 130, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/19227219)", 14, "img/ilanlar/mustakil-eskisehir/14.jpg", true, false, 11, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 131, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777842)", 1, "img/ilanlar/mustakil-nilufer/01.jpg", true, true, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 132, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777840)", 2, "img/ilanlar/mustakil-nilufer/02.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 133, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777845)", 3, "img/ilanlar/mustakil-nilufer/03.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 134, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777846)", 4, "img/ilanlar/mustakil-nilufer/04.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 135, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777847)", 5, "img/ilanlar/mustakil-nilufer/05.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 136, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777837)", 6, "img/ilanlar/mustakil-nilufer/06.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 137, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777838)", 7, "img/ilanlar/mustakil-nilufer/07.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 138, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777839)", 8, "img/ilanlar/mustakil-nilufer/08.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 139, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777843)", 9, "img/ilanlar/mustakil-nilufer/09.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 140, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777844)", 10, "img/ilanlar/mustakil-nilufer/10.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 141, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777848)", 11, "img/ilanlar/mustakil-nilufer/11.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 142, null, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Fotoğraf: Curtis Adams / Pexels (pexels.com/photo/36777849)", 12, "img/ilanlar/mustakil-nilufer/12.jpg", true, false, 12, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "FloorInfo", "HasPool", "Title", "TotalFloors" },
                values: new object[] { "Ölüdeniz'e 7 dakika mesafede, çam ormanı ile çevrili sakin bir konumda, taş cepheli tek katlı yıllık kiralık villa. Geniş salon ve şömineli oturma alanı, ada tipi mutfak, dört yatak odası ve üç banyo bulunmaktadır. Villa tamamen eşyalı olarak kiraya verilecektir.\n\nGeniş bahçe, oturma ve ateş çukuru bulunan dış alan, giyinme odası ve iki araçlık otopark mevcuttur. Uzun dönem kiracı tercih edilmektedir. Kira bedeline aidat dahil değildir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Tek Kat", false, "Fethiye Ovacık'ta Doğa İçinde Eşyalı 4+1 Taş Villa", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 70);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 81);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 82);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 83);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 84);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 85);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 86);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 87);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 88);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 89);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 90);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 91);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 92);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 93);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 94);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 95);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 96);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 97);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 98);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 99);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 100);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 120);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 121);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 122);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 123);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 124);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 125);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 126);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 127);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 128);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 129);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 130);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 131);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 132);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 133);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 134);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 135);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 136);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 137);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 138);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 139);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 140);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 141);

            migrationBuilder.DeleteData(
                table: "ListingPhotos",
                keyColumn: "Id",
                keyValue: 142);

            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "FloorInfo", "HasPool", "Title", "TotalFloors" },
                values: new object[] { "Ölüdeniz'e 7 dakika mesafede, çam ormanı ile çevrili sakin bir konumda yıllık kiralık villa. Geniş salon ve şömineli oturma alanı, ada tipi mutfak, dört yatak odası ve üç banyo bulunmaktadır. Villa tamamen eşyalı olarak kiraya verilecektir.\n\nÖzel havuz, çardaklı bahçe, barbekü alanı ve iki araçlık otopark mevcuttur. Uzun dönem kiracı tercih edilmektedir. Kira bedeline aidat dahil değildir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Dubleks", true, "Fethiye Ovacık'ta Doğa İçinde Eşyalı 4+1 Havuzlu Villa", 2 });
        }
    }
}
