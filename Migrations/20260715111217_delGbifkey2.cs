using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace El_3ear.Migrations
{
    /// <inheritdoc />
    public partial class delGbifkey2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GbifKey",
                table: "Categories");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GbifKey",
                table: "Categories",
                type: "int",
                nullable: true);
        }
    }
}
