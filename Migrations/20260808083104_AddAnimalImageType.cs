using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace El_3ear.Migrations
{
    /// <inheritdoc />
    public partial class AddAnimalImageType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "AnimalImages",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "AnimalImages");
        }
    }
}
