using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FeedBackSystem.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminCompatibilityFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ResultadoActual",
                table: "Feedbacks");

            migrationBuilder.RenameColumn(
                name: "ResultadoEsperado",
                table: "Feedbacks",
                newName: "FechaCompletado");

            migrationBuilder.AlterColumn<string>(
                name: "Usuario",
                table: "Feedbacks",
                type: "TEXT",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Feedbacks",
                type: "TEXT",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "Feedbacks",
                type: "TEXT",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "Completado",
                table: "Feedbacks",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaSolicitud",
                table: "Feedbacks",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "NivelUrgencia",
                table: "Feedbacks",
                type: "TEXT",
                maxLength: 15,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Solicitante",
                table: "Feedbacks",
                type: "TEXT",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TipoPrincipal",
                table: "Feedbacks",
                type: "TEXT",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TipoSecundario",
                table: "Feedbacks",
                type: "TEXT",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Area",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "Completado",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "FechaSolicitud",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "NivelUrgencia",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "Solicitante",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "TipoPrincipal",
                table: "Feedbacks");

            migrationBuilder.DropColumn(
                name: "TipoSecundario",
                table: "Feedbacks");

            migrationBuilder.RenameColumn(
                name: "FechaCompletado",
                table: "Feedbacks",
                newName: "ResultadoEsperado");

            migrationBuilder.AlterColumn<string>(
                name: "Usuario",
                table: "Feedbacks",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Tipo",
                table: "Feedbacks",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultadoActual",
                table: "Feedbacks",
                type: "TEXT",
                nullable: true);
        }
    }
}
