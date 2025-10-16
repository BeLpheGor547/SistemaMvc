using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SisremaPrueba.Migrations
{
    /// <inheritdoc />
    public partial class Migracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Sexo",
                columns: table => new
                {
                    IIDSEXO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sexo", x => x.IIDSEXO);
                });

            migrationBuilder.CreateTable(
                name: "Alumno",
                columns: table => new
                {
                    IIDALUMNO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    APPATERNO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    APMATERNO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FECHANACIMIENTO = table.Column<DateTime>(type: "datetime", nullable: false),
                    IIDSEXO = table.Column<int>(type: "int", nullable: false),
                    TELEFONO = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    BHABILITADO = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alumno", x => x.IIDALUMNO);
                    table.ForeignKey(
                        name: "FK_Alumno_Sexo_IIDSEXO",
                        column: x => x.IIDSEXO,
                        principalTable: "Sexo",
                        principalColumn: "IIDSEXO",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Sexo",
                columns: new[] { "IIDSEXO", "NOMBRE" },
                values: new object[,]
                {
                    { 1, "MASCULINO M" },
                    { 2, "FEMENINO F" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alumno_IIDSEXO",
                table: "Alumno",
                column: "IIDSEXO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alumno");

            migrationBuilder.DropTable(
                name: "Sexo");
        }
    }
}
