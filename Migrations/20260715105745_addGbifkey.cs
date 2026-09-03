using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace El_3ear.Migrations
{
    /// <inheritdoc />
    public partial class addGbifkey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GbifKey",
                table: "Categories",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "GbifKey",
                table: "Animals",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GbifKey",
                table: "Categories");

            migrationBuilder.DropColumn(
                name: "GbifKey",
                table: "Animals");
        }
    }
}
