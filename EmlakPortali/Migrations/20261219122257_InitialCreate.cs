using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Message = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Url = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Icon = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Color = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Listings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListingNo = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ListingType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    City = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    District = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Neighborhood = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    NearbyPlaces = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    GrossArea = table.Column<int>(type: "int", nullable: false),
                    NetArea = table.Column<int>(type: "int", nullable: true),
                    RoomCount = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    BathroomCount = table.Column<int>(type: "int", nullable: true),
                    BuildingAge = table.Column<int>(type: "int", nullable: true),
                    FloorInfo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    TotalFloors = table.Column<int>(type: "int", nullable: true),
                    HeatingType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    HasBalcony = table.Column<bool>(type: "bit", nullable: false),
                    HasGarden = table.Column<bool>(type: "bit", nullable: false),
                    HasParking = table.Column<bool>(type: "bit", nullable: false),
                    HasElevator = table.Column<bool>(type: "bit", nullable: false),
                    IsFurnished = table.Column<bool>(type: "bit", nullable: false),
                    InComplex = table.Column<bool>(type: "bit", nullable: false),
                    HasPool = table.Column<bool>(type: "bit", nullable: false),
                    HasSecurity = table.Column<bool>(type: "bit", nullable: false),
                    Dues = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Deposit = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DeedStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ZoningStatus = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsFeatured = table.Column<bool>(type: "bit", nullable: false),
                    ViewCount = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Listings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Listings_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListingId = table.Column<int>(type: "int", nullable: false),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Comments_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Favorites",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ListingId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Favorites", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Favorites_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Favorites_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ListingPhotos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListingId = table.Column<int>(type: "int", nullable: false),
                    FilePath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsCover = table.Column<bool>(type: "bit", nullable: false),
                    Credit = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingPhotos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingPhotos_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ListingRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListingId = table.Column<int>(type: "int", nullable: false),
                    AppUserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestType = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PreferredDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AdminNote = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    RespondedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Updated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListingRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListingRequests_AspNetUsers_AppUserId",
                        column: x => x.AppUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ListingRequests_Listings_ListingId",
                        column: x => x.ListingId,
                        principalTable: "Listings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Description", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "a1f0c3b2-0000-4000-8000-000000000001", "c0a1b2c3-0001", "Yönetici: yönetim paneline tam erişim", "Admin", "ADMIN" },
                    { "a1f0c3b2-0000-4000-8000-000000000002", "c0a1b2c3-0002", "Üye: favori, talep ve yorum işlemleri", "Uye", "UYE" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Created", "Description", "DisplayOrder", "Icon", "IsActive", "Kind", "Name", "Slug", "Updated" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Bahçeli, havuzlu ve geniş yaşam alanlı villalar", 1, "fa-swimming-pool", true, 1, "Villa", "villa", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Güvenlikli, sosyal olanaklı rezidans daireleri", 2, "fa-hotel", true, 1, "Rezidans", "rezidans", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Apartman ve site içi daireler", 3, "fa-building", true, 1, "Daire", "daire", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Plaza katları ve cadde üzeri ofisler", 4, "fa-briefcase", true, 2, "Ofis", "ofis", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Cadde ve çarşı içi dükkan ve mağazalar", 5, "fa-store", true, 2, "Dükkan / Mağaza", "dukkan-magaza", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Bahçeli müstakil evler", 6, "fa-home", true, 1, "Müstakil Ev", "mustakil-ev", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "İmarlı arsa ve tarlalar", 7, "fa-map-marked-alt", true, 3, "Arsa", "arsa", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Denize yakın yazlık evler", 8, "fa-umbrella-beach", true, 1, "Yazlık", "yazlik", new DateTime(2026, 12, 1, 10, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "Id", "Address", "BathroomCount", "BuildingAge", "CategoryId", "City", "Created", "DeedStatus", "Deposit", "Description", "District", "Dues", "FloorInfo", "GrossArea", "HasBalcony", "HasElevator", "HasGarden", "HasParking", "HasPool", "HasSecurity", "HeatingType", "InComplex", "IsActive", "IsFeatured", "IsFurnished", "ListingNo", "ListingType", "NearbyPlaces", "Neighborhood", "NetArea", "Price", "RoomCount", "Status", "Title", "TotalFloors", "Updated", "ViewCount", "ZoningStatus" },
                values: new object[,]
                {
                    { 1, "Hurma Mah. Akdeniz Bulvarı yakını", 4, 2, 1, "Antalya", new DateTime(2026, 12, 2, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", null, "Konyaaltı Hurma Mahallesi'nde, Beydağları ve deniz manzarasına sahip, 650 m² arsa içinde konumlanan tripleks villa. Giriş katta geniş salon, açık mutfak ve misafir WC; üst katta ebeveyn banyolu yatak odası ile birlikte toplam dört yatak odası bulunur. Bodrum katta hobi odası ve çamaşır odası yer alır.\n\nVilla; yerden ısıtma, merkezi klima, akıllı ev sistemi, özel yüzme havuzu, peyzajlı bahçe ve iki araçlık kapalı otopark ile teslim edilecektir. Sahile araçla 5 dakika, Antalya Havalimanı'na 25 dakika mesafededir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Konyaaltı", null, "Tripleks", 420, true, false, true, true, true, true, "Yerden Isıtma", false, true, true, false, "EP100001", 1, "Konyaaltı Sahili 2,5 km; Migros AVM 3 km; özel okullar 1,5 km; Antalya Havalimanı 25 dk", "Hurma Mahallesi", 360, 24500000m, "5+1", 1, "Konyaaltı'nda Deniz Manzaralı Havuzlu 5+1 Villa", 3, new DateTime(2026, 12, 2, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 2, "Ovacık Mah. Hisar Yolu üzeri", 3, 6, 1, "Muğla", new DateTime(2026, 12, 3, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", 190000m, "Ölüdeniz'e 7 dakika mesafede, çam ormanı ile çevrili sakin bir konumda yıllık kiralık villa. Geniş salon ve şömineli oturma alanı, ada tipi mutfak, dört yatak odası ve üç banyo bulunmaktadır. Villa tamamen eşyalı olarak kiraya verilecektir.\n\nÖzel havuz, çardaklı bahçe, barbekü alanı ve iki araçlık otopark mevcuttur. Uzun dönem kiracı tercih edilmektedir. Kira bedeline aidat dahil değildir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Fethiye", null, "Dubleks", 280, true, false, true, true, true, false, "Klima", false, true, true, true, "EP100002", 2, "Ölüdeniz Plajı 7 dk; Hisarönü çarşı 3 dk; Fethiye merkez 15 dk; Dalaman Havalimanı 55 dk", "Ovacık Mahallesi", 240, 95000m, "4+1", 1, "Fethiye Ovacık'ta Doğa İçinde Eşyalı 4+1 Havuzlu Villa", 2, new DateTime(2026, 12, 3, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 3, "Barbaros Mah. Begonya Sok.", 2, 4, 2, "İstanbul", new DateTime(2026, 12, 4, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", null, "İstanbul Finans Merkezi'ne yürüme mesafesinde, 24 saat güvenlikli ve resepsiyon hizmetli rezidansın 18. katında 2+1 daire. Salon ve mutfak açık plan olarak tasarlanmış, iki yatak odasından biri ebeveyn banyoludur.\n\nRezidans içinde kapalı havuz, fitness salonu, sauna, çocuk oyun alanı ve kapalı otopark bulunur. Daire boş olup hemen teslim edilebilir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Ataşehir", 6500m, "18. Kat", 125, true, true, false, true, true, true, "Merkezi (Pay Ölçer)", true, true, true, false, "EP100003", 1, "Finans Merkezi 600 m; Metro (M4) 900 m; Watergarden AVM 1 km; TEM bağlantısı 2 km", "Barbaros Mahallesi", 98, 11750000m, "2+1", 1, "Ataşehir'de Finans Merkezi Manzaralı 2+1 Rezidans Dairesi", 32, new DateTime(2026, 12, 4, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 4, "Adalet Mah. Manas Bulvarı", 1, 3, 2, "İzmir", new DateTime(2026, 12, 5, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", 76000m, "İzmir Bayraklı'nın yeni iş merkezinde, körfez manzaralı rezidansın 21. katında eşyalı 1+1 daire. Ankastre mutfak, çamaşır makinesi, bulaşık makinesi ve klima mevcuttur.\n\nRezidans; 7/24 güvenlik, kapalı otopark, fitness salonu ve açık havuz olanaklarına sahiptir. Aidat kiracıya aittir. Çalışan profesyoneller için uygundur.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Bayraklı", 4200m, "21. Kat", 72, true, true, false, true, true, true, "Merkezi (Pay Ölçer)", true, true, false, true, "EP100004", 2, "Bayraklı Metro 500 m; Folkart Towers 400 m; Alsancak 10 dk; Karşıyaka iskelesi 15 dk", "Adalet Mahallesi", 55, 38000m, "1+1", 1, "Bayraklı'da Körfez Manzaralı Eşyalı 1+1 Rezidans", 30, new DateTime(2026, 12, 5, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 5, "Fener Mah. Tekelioğlu Cad. yakını", 2, 8, 3, "Antalya", new DateTime(2026, 12, 6, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", null, "Lara Caddesi'ne yakın, havuzlu ve güvenlikli sitede ara katta 3+1 daire. Salon güney cepheli ve balkonludur; mutfak kapalı ve ankastre setlidir. Ebeveyn yatak odasında banyo ve giyinme odası bulunur.\n\nSite içinde açık yüzme havuzu, çocuk parkı, kapalı otopark ve 24 saat güvenlik mevcuttur. Doğalgaz kombi ile ısınmaktadır. Krediye uygundur.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Muratpaşa", 1750m, "3. Kat", 165, true, true, false, true, true, true, "Doğalgaz (Kombi)", true, true, true, false, "EP100005", 1, "Lara Plajı 2 km; TerraCity AVM 1,2 km; tramvay durağı 800 m; okullar 500 m", "Fener Mahallesi", 140, 7450000m, "3+1", 1, "Muratpaşa Fener'de Site İçinde Havuzlu 3+1 Daire", 6, new DateTime(2026, 12, 6, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 6, "Ayrancı Mah. Hoşdere Cad. yakını", 1, 18, 3, "Ankara", new DateTime(2026, 12, 7, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", 64000m, "Ayrancı'nın sakin sokaklarından birinde, bakımlı apartmanın 2. katında 3+1 daire. Salon ve oturma odası birbirine açılır; mutfak geniş ve balkonludur. Daire yeni boyanmış olup laminat parke döşelidir.\n\nDoğalgaz kombi ile ısınır, binada asansör ve açık otopark bulunur. Okullara, marketlere ve toplu ulaşıma yürüme mesafesindedir. Evcil hayvan kabul edilmemektedir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Çankaya", 900m, "2. Kat", 140, true, true, false, true, false, false, "Doğalgaz (Kombi)", false, true, false, false, "EP100006", 2, "Kuğulu Park 1,5 km; Kızılay 10 dk; okullar 300 m; otobüs durağı 100 m", "Ayrancı Mahallesi", 120, 32000m, "3+1", 1, "Çankaya Ayrancı'da Metroya Yakın 3+1 Kiralık Daire", 5, new DateTime(2026, 12, 7, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 7, "Esentepe Mah. Büyükdere Cad.", 2, 10, 4, "İstanbul", new DateTime(2026, 12, 8, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", 370000m, "Büyükdere Caddesi üzerinde A sınıfı plazanın 12. katında, kullanıma hazır ofis katı. Açık çalışma alanı, iki yönetici odası, 10 kişilik toplantı salonu, mutfak ve iki WC bulunmaktadır.\n\nYükseltilmiş döşeme, asma tavan, merkezi iklimlendirme, fiber altyapı ve jeneratör mevcuttur. Bina 7/24 güvenlikli olup iki araçlık otopark tahsis edilmiştir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Şişli", 15000m, "12. Kat", 250, false, true, false, true, false, true, "Merkezi Klima (VRF)", false, true, true, false, "EP100007", 2, "Gayrettepe Metro 400 m; Zincirlikuyu Metrobüs 1 km; Zorlu Center 1,5 km", "Esentepe Mahallesi", 220, 185000m, "4 Bölüm", 1, "Şişli Esentepe'de Plaza Katında 250 m² Hazır Ofis", 24, new DateTime(2026, 12, 8, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 8, "Elmalı Mah. Atatürk Cad. yakını", 1, 15, 4, "Antalya", new DateTime(2026, 12, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", null, "Işıklar Caddesi'ne yakın iş merkezinin 4. katında, 3 oda ve bekleme salonundan oluşan ofis. Avukatlık, mali müşavirlik ve danışmanlık büroları için uygundur.\n\nAsansör, kamera sistemi ve kapıcı hizmeti mevcuttur. Doğalgaz kombi ile ısınmaktadır. (Bu ilan satıldı olarak işaretlenmiştir.)\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Muratpaşa", 1200m, "4. Kat", 120, false, true, false, false, false, true, "Doğalgaz (Kombi)", false, false, false, false, "EP100008", 1, "Kaleiçi 1 km; tramvay durağı 200 m; adliye 3 km", "Elmalı Mahallesi", 105, 6200000m, "3+1", 3, "Muratpaşa'da Cadde Üzeri 120 m² Satılık Ofis", 6, new DateTime(2026, 12, 10, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 9, "Alsancak Mah. Kıbrıs Şehitleri Cad. yakını", 1, 25, 5, "İzmir", new DateTime(2026, 12, 9, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", 150000m, "Alsancak'ın en işlek yaya sokaklarından birinde, iki cepheli vitrinli köşe dükkan. Zemin kat 85 m² satış alanı, asma kat 30 m² depo/ofis olarak kullanılabilir.\n\nKafe, butik veya mağaza kullanımına uygundur. Elektrik ve su abonelikleri hazırdır, WC ve küçük mutfak alanı mevcuttur.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Konak", null, "Zemin + Asma Kat", 115, false, false, false, false, false, false, "Klima", false, true, false, false, "EP100009", 2, "Alsancak Garı 600 m; Kordon 400 m; metro 900 m", "Alsancak Mahallesi", 105, 75000m, null, 1, "Alsancak'ta Yaya Bölgesinde Kiralık Köşe Dükkan", 4, new DateTime(2026, 12, 9, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 10, "Kızıltoprak Mah. Aspendos Bulvarı yakını", 1, 12, 5, "Antalya", new DateTime(2026, 12, 10, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", null, "Aspendos Bulvarı'na paralel ana cadde üzerinde, 6 metre cepheli geniş vitrinli mağaza. Zemin kat satış alanı ve bodrum kat depo olarak kullanılmaktadır.\n\nYüksek yaya ve araç trafiği bulunan bölgede, kiracısız olarak satılıktır. Mağaza önü otopark alanı mevcuttur.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Muratpaşa", null, "Zemin + Bodrum", 180, false, false, false, true, false, false, "Klima", false, true, false, false, "EP100010", 1, "Aspendos Bulvarı 150 m; Antalya Otogarı 6 km; Muratpaşa Belediyesi 1 km", "Kızıltoprak Mahallesi", 165, 9800000m, null, 1, "Kızıltoprak'ta Ana Cadde Üzeri Satılık Mağaza", 5, new DateTime(2026, 12, 10, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 11, "Batıkent Mah. Çevre Yolu yakını", 2, 9, 6, "Eskişehir", new DateTime(2026, 12, 11, 9, 30, 0, 0, DateTimeKind.Unspecified), "Müstakil Tapulu", null, "Sakin bir yerleşim bölgesinde, 500 m² bahçe içinde iki katlı müstakil ev. Giriş katta salon, mutfak ve misafir odası; üst katta üç yatak odası ve iki banyo bulunur.\n\nMeyve ağaçlı bahçe, kamelya, kapalı garaj ve depo mevcuttur. Doğalgaz kombi ile ısınmaktadır. Aile yaşamı için ideal, okullara ve markete yakındır.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Tepebaşı", null, "Dubleks", 230, true, false, true, true, false, false, "Doğalgaz (Kombi)", false, true, true, false, "EP100011", 1, "Tramvay durağı 700 m; Espark AVM 5 km; okullar 400 m", "Batıkent Mahallesi", 200, 8900000m, "4+1", 1, "Eskişehir Tepebaşı'nda 500 m² Bahçeli 4+1 Müstakil Ev", 2, new DateTime(2026, 12, 11, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 12, "Görükle Mah. Üniversite Cad. yakını", 1, 14, 6, "Bursa", new DateTime(2026, 12, 1, 9, 30, 0, 0, DateTimeKind.Unspecified), "Müstakil Tapulu", 56000m, "Nilüfer Görükle'de, üniversiteye yakın, bahçeli tek katlı müstakil ev. Salon, üç yatak odası, mutfak ve banyo bulunmaktadır.\n\nBahçe sulama sistemi ve araç park alanı mevcuttur. (Bu ilan kiralandı olarak işaretlenmiştir.)\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Nilüfer", null, "Tek Kat", 150, false, false, true, true, false, false, "Doğalgaz (Kombi)", false, false, false, false, "EP100012", 2, "Uludağ Üniversitesi 2 km; metro 4 km; market 300 m", "Görükle Mahallesi", 130, 28000m, "3+1", 4, "Nilüfer'de Bahçeli 3+1 Kiralık Müstakil Ev", 1, new DateTime(2026, 12, 12, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 13, "Yeşilbayır Mah. Ada 112 Parsel 7", null, null, 7, "Antalya", new DateTime(2026, 12, 12, 9, 30, 0, 0, DateTimeKind.Unspecified), "Müstakil Tapulu", null, "Döşemealtı Yeşilbayır'da, villa projeleriyle gelişen bölgede, yola cepheli 1.250 m² imarlı arsa. Emsal 0,30 olup iki katlı villa yapımına uygundur.\n\nElektrik ve su hattı arsa sınırına kadar gelmektedir. Toros Dağları manzaralı, düz ve kullanışlı bir parseldir. Tek tapu, hisse yoktur.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Döşemealtı", null, null, 1250, false, false, false, false, false, false, null, false, true, false, false, "EP100013", 1, "Antalya merkez 20 dk; Döşemealtı Belediyesi 4 km; Antalya-Burdur yolu 2 km", "Yeşilbayır Mahallesi", null, 6750000m, null, 1, "Döşemealtı'nda Villa İmarlı 1.250 m² Satılık Arsa", null, new DateTime(2026, 12, 12, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, "Villa İmarlı (Emsal 0,30)" },
                    { 14, "Ören Yolu üzeri", null, null, 7, "Muğla", new DateTime(2026, 12, 13, 9, 30, 0, 0, DateTimeKind.Unspecified), "Müstakil Tapulu", null, "Milas Ören yolu üzerinde, uzaktan deniz manzarası gören, içinde 120 adet zeytin ağacı bulunan 5.400 m² tarla. Yola cephesi 45 metredir.\n\nTarımsal kullanım ve bağ evi yapımına uygundur. Elektrik direği 150 metre mesafededir. Tapu tek ve müstakildir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Milas", null, null, 5400, false, false, false, false, false, false, null, false, true, false, false, "EP100014", 1, "Ören sahili 6 km; Milas merkez 35 km; Bodrum-Milas Havalimanı 40 km", "Ören Mahallesi", null, 3900000m, null, 1, "Milas'ta Deniz Manzaralı 5.400 m² Zeytinlik Tarla", null, new DateTime(2026, 12, 13, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, "Tarla (Tarımsal Alan)" },
                    { 15, "Gümüşlük Mah. Sahil yolu yakını", 2, 7, 8, "Muğla", new DateTime(2026, 12, 14, 9, 30, 0, 0, DateTimeKind.Unspecified), "Kat Mülkiyetli", null, "Gümüşlük'ün ünlü gün batımı manzarasına sahip, denize 300 metre mesafede, ortak havuzlu küçük bir sitede 3+1 yazlık ev. Geniş teras ve bahçe kullanımı mevcuttur.\n\nEv eşyalı olarak satılmaktadır. Klima, güneş enerjisi ve otopark bulunur. Restoranlar ve iskele yürüme mesafesindedir.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Bodrum", 3000m, "Dubleks", 145, true, false, true, true, true, false, "Klima", true, true, true, true, "EP100015", 1, "Gümüşlük sahili 300 m; Bodrum merkez 25 dk; Milas-Bodrum Havalimanı 50 dk", "Gümüşlük Mahallesi", 125, 16500000m, "3+1", 1, "Bodrum Gümüşlük'te Denize 300 m Bahçeli 3+1 Yazlık", 2, new DateTime(2026, 12, 14, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null },
                    { 16, "Namık Kemal Mah. taş evler bölgesi", 1, 60, 8, "Balıkesir", new DateTime(2026, 12, 15, 9, 30, 0, 0, DateTimeKind.Unspecified), "Müstakil Tapulu", 60000m, "Cunda Adası'nın tarihi dokusunda, restore edilmiş taş evde 2+1 yazlık. Haziran–Eylül dönemi için aylık kiralanmaktadır. Ev eşyalı olup avlu ve teras kullanımı mevcuttur.\n\nSahile ve balık restoranlarına yürüme mesafesindedir. Klima, çamaşır makinesi ve internet bulunur.\n\nBu ilan temsilîdir; ders projesi kapsamında örnek veri olarak hazırlanmıştır.", "Ayvalık", null, "Dubleks", 110, true, false, true, false, false, false, "Klima", false, true, false, true, "EP100016", 2, "Cunda sahili 250 m; Ayvalık merkez 10 dk; Sarımsaklı plajı 20 dk", "Cunda (Alibey Adası)", 95, 60000m, "2+1", 1, "Ayvalık Cunda'da Sezonluk Kiralık Taş Yazlık 2+1", 2, new DateTime(2026, 12, 15, 9, 30, 0, 0, DateTimeKind.Unspecified), 0, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Slug",
                table: "Categories",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_AppUserId",
                table: "Comments",
                column: "AppUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ListingId_Status",
                table: "Comments",
                columns: new[] { "ListingId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_AppUserId_ListingId",
                table: "Favorites",
                columns: new[] { "AppUserId", "ListingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Favorites_ListingId",
                table: "Favorites",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingPhotos_ListingId_DisplayOrder",
                table: "ListingPhotos",
                columns: new[] { "ListingId", "DisplayOrder" });

            migrationBuilder.CreateIndex(
                name: "IX_ListingRequests_AppUserId_ListingId",
                table: "ListingRequests",
                columns: new[] { "AppUserId", "ListingId" },
                unique: true,
                filter: "[Status] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_ListingRequests_ListingId",
                table: "ListingRequests",
                column: "ListingId");

            migrationBuilder.CreateIndex(
                name: "IX_ListingRequests_Status",
                table: "ListingRequests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_CategoryId",
                table: "Listings",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_City",
                table: "Listings",
                column: "City");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_ListingNo",
                table: "Listings",
                column: "ListingNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Listings_Price",
                table: "Listings",
                column: "Price");

            migrationBuilder.CreateIndex(
                name: "IX_Listings_Status_ListingType",
                table: "Listings",
                columns: new[] { "Status", "ListingType" });

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_IsRead",
                table: "Notifications",
                column: "IsRead");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Favorites");

            migrationBuilder.DropTable(
                name: "ListingPhotos");

            migrationBuilder.DropTable(
                name: "ListingRequests");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Listings");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
