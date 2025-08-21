using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedBackSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddRevisadoField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Revisado",
                table: "Feedbacks",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Revisado",
                table: "Feedbacks");
        }
    }
}
