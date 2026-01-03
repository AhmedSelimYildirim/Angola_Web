using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Angola_Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class YilSutunuEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Yil",
                table: "Sehirler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Yil",
                table: "Sehirler");
        }
    }
}
