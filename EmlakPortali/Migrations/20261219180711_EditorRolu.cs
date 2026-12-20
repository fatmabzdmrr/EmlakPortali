using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmlakPortali.Migrations
{
    /// <inheritdoc />
    public partial class EditorRolu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Description", "Name", "NormalizedName" },
                values: new object[] { "a1f0c3b2-0000-4000-8000-000000000003", "c0a1b2c3-0003", "Editör: ilan yönetimi ve yorum onayı (kullanıcı, rol, kategori, talep ve mesaj yönetimine erişemez)", "Editor", "EDITOR" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "a1f0c3b2-0000-4000-8000-000000000003");
        }
    }
}
